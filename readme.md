# XenoAtom.Logging [![ci](https://github.com/XenoAtom/XenoAtom.Logging/actions/workflows/ci.yml/badge.svg)](https://github.com/XenoAtom/XenoAtom.Logging/actions/workflows/ci.yml) [![NuGet](https://img.shields.io/nuget/v/XenoAtom.Logging.svg)](https://www.nuget.org/packages/XenoAtom.Logging/)

<img align="right" width="256px" height="256px" src="https://raw.githubusercontent.com/XenoAtom/XenoAtom.Logging/main/img/XenoAtom.Logging.png">

XenoAtom.Logging is a high-performance structured logging runtime for .NET, designed for **zero allocations on the hot path** and predictable throughput in both sync and async modes.
It includes a high-efficiency interpolated logging API, structured properties/scopes, source-generated formatters, and production-grade file/JSON sinks.

## ✨ Features

- **Performance-first (zero allocations on the hot path)**:
  - Allocation-aware interpolated-string handlers (`Trace`/`Debug`/`Info`/`Warn`/`Error`/`Fatal`)
  - Formatting into `Span<char>` with pooled buffers and optional segment metadata
- **Sync by default, async when you need it**:
  - Default mode is synchronous
  - Optional asynchronous mode with bounded queue and overflow policy (`Drop`, `DropAndNotify`, `Block`), and room reserved for warnings and errors
- **Structured logging**:
  - Typed per-message properties (`LogProperties`), without boxing nor allocation
  - `[LogMethod]` methods, whose parameters become typed properties with the template of the message
  - Scopes (`BeginScope`) that follow asynchronous flows
  - `LogMessageBuilder` to build a message with loops and conditions
- **Binary records**:
  - `LogRecord` encodes a message to store it or to send it to another process, reads it safely and dispatches it again
- **Template-driven text formatting (source generation)**:
  - `LogFormatter` base class with shared settings (`LevelFormat`, `TimestampFormat`)
  - Generated template formatters (e.g. `StandardLogFormatter`) and segment kinds for rich sinks
- **Terminal integration without `System.Console`**:
  - `XenoAtom.Logging.Terminal` uses `XenoAtom.Terminal` for markup-aware output
  - `TerminalLogControlWriter` targets `XenoAtom.Terminal.UI.Controls.LogControl` for fullscreen/log-viewer apps
  - **Visual attachments**: log calls can attach `XenoAtom.Terminal.UI.Visual` (tables, layouts, rich widgets)
  - Terminal docs: https://xenoatom.github.io/terminal
- **Production file and JSON sinks**:
  - Rolling + retention (`FileLogWriter`, `JsonFileLogWriter`)
  - Failure policies and durability options
- **Memory and async writers**:
  - `MemoryLogWriter` keeps the latest messages in a fixed memory, and can replay them to another writer
  - `AsyncLogWriter` gives a slow writer its own queue and thread
- **Operational support**:
  - A failing writer affects neither the other writers nor the caller, and is reported to `LogManagerConfig.ErrorHandler`
  - `LogManager.Flush()`, and `LogManager.Shutdown()` that reports lost messages and writers that could not be closed
  - Writers can be added and removed at runtime with `ApplyChanges()`
  - Runtime diagnostics via `LogManager.GetDiagnostics()` (`DroppedMessages`, `ErrorCount`)
  - NativeAOT and trimming oriented (`IsAotCompatible`, `IsTrimmable`)

![Screenshot](https://raw.githubusercontent.com/XenoAtom/XenoAtom.Logging/main/img/screenshot.png)

And the integration with LogControl:

![Integration with LogControl](https://raw.githubusercontent.com/XenoAtom/XenoAtom.Logging/main/img/xenoatom-logcontrol.gif)

> [!NOTE]
> XenoAtom.Logging does not aim to be compatible with `Microsoft.Extensions.Logging` today. A bridge may be added later, but the runtime is designed to stand on its own.

## 📐 Requirements (.NET 10 / C# 14)

XenoAtom.Logging targets `net10.0` and requires the .NET 10 SDK (C# 14).

## 📦 Package layout

```sh
dotnet add package XenoAtom.Logging
dotnet add package XenoAtom.Logging.Terminal
```

- `XenoAtom.Logging`: core runtime, formatters, stream/file/JSON writers
- `XenoAtom.Logging` also ships the generators/analyzers in-package (`analyzers/dotnet/cs`)
- `XenoAtom.Logging.Terminal`: terminal sink using `XenoAtom.Terminal` and `XenoAtom.Terminal.UI`

## 🚀 Quick start

```csharp
using XenoAtom.Logging;
using XenoAtom.Logging.Writers;

var config = new LogManagerConfig
{
    RootLogger =
    {
        MinimumLevel = LogLevel.Info,
        Writers =
        {
            new FileLogWriter(
                new FileLogWriterOptions("logs/app.log")
                {
                    FileSizeLimitBytes = 10 * 1024 * 1024,
                    RollingInterval = FileRollingInterval.Daily,
                    RollOnStartup = true,
                    RetainedFileCountLimit = 7
                })
        }
    }
};

LogManager.Initialize(config); // sync processor by default

var logger = LogManager.GetLogger("Sample");
logger.Info($"Hello {42}");

LogManager.Shutdown();
```

`FileLogWriter` starts each process with a clean active file by default: an existing `app.log` is archived as
`app.yyyy-MM-dd-HH_mm_ss_fff.log`, and retention keeps the newest 31 archives unless overridden.
Other processes can read the active file, but each process needs its own file to write to.

Enable async processing:

```csharp
config.ErrorHandler = error =>
{
    Console.Error.WriteLine($"[logging error] {error.Writer}: {error.Exception}");
};

LogManager.InitializeForAsync(config);
```

## 🖥️ Terminal markup and visuals

Markup payload logging (terminal sink):

```csharp
logger.InfoMarkup("[green]ready[/]");
logger.ErrorMarkup($"[bold red]failed[/] id={requestId}");
```

Markup tags in the values are escaped. See [Terminal Integration](site/docs/terminal.md).

Visual attachments via `XenoAtom.Terminal.UI` (rendered under the log line by `TerminalLogWriter`):

```csharp
using XenoAtom.Terminal.UI;
using XenoAtom.Terminal.UI.Controls;

var table = new Table()
    .Headers("Step", "Status", "Duration")
    .AddRow("Initialize", "OK", "00:00.045")
    .AddRow("ProcessRequest", "FAILED", "00:00.003");

logger.Info(table, "Run summary");
logger.InfoMarkup(table, "[bold]Run summary (styled)[/]");
```

`TerminalLogWriter` and `TerminalLogControlWriter` both expose `Styles` and `SegmentStyleResolver` for per-segment and per-level styling.

## 🧵 Thread safety

- `LogManager` and `Logger` are safe for concurrent logging.
- Configure `LogManagerConfig`, `LoggerConfig.Writers`, and writer filter collections from a single thread, then call `ApplyChanges()` when done.
- `LogProperties` is a mutable value type; avoid copying populated instances and dispose only the owner instance.
- Writer exceptions do not propagate to callers: use `ErrorHandler` and diagnostics to observe them.

See the thread-safety documentation at https://xenoatom.github.io/logging/docs/thread-safety/.

## 📖 Documentation

Full documentation is available at https://xenoatom.github.io/logging/docs.

## 🪪 License

This software is released under the [BSD-2-Clause license](https://opensource.org/licenses/BSD-2-Clause).

## 🤗 Author

Alexandre Mutel aka [xoofx](https://xoofx.github.io).
