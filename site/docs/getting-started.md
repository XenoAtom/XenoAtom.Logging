---
title: "Getting Started"
---

# Getting Started

This guide starts with a minimal setup, then covers async mode and terminal output.

## 1. Install packages

Core runtime:

```sh
dotnet add package XenoAtom.Logging
```

Optional terminal integration:

```sh
dotnet add package XenoAtom.Logging.Terminal
```

## 2. Minimal synchronous setup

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
            new StreamLogWriter(Console.OpenStandardOutput())
        }
    }
};

LogManager.Initialize(config);

var logger = LogManager.GetLogger("App");
logger.Info("Application started");
logger.Warn($"Retry attempt = {3}");

LogManager.Shutdown();
```

Key points:

- `Initialize` defaults to synchronous processing.
- `GetLogger("App")` resolves a logger category.
- `Shutdown()` flushes and disposes writers. See [Flush, Shutdown and Failures](shutdown.md).
- A logger is enabled at a level only if a writer accepts this level, so a disabled log call formats nothing.

## 3. Switch to asynchronous processing

When throughput is high, initialize for async processing:

```csharp
var config = new LogManagerConfig
{
    AsyncLogMessageQueueCapacity = 4096,
    ErrorHandler = error =>
    {
        Console.Error.WriteLine($"[logging error] {error.Writer}: {error.Exception.Message}");
    },
    RootLogger =
    {
        MinimumLevel = LogLevel.Info,
        OverflowMode = LoggerOverflowMode.Block,
        Writers =
        {
            new FileLogWriter("logs/app.log")
        }
    }
};

LogManager.InitializeForAsync(config);
```

`OverflowMode` is what a log call does when the queue is full:

- `DropAndNotify` (default): drops the message. A warning of the logger `XenoAtom.Logging` then gives the number of dropped messages, at most once per second.
- `Drop`: drops the message. It is only counted in `LogManager.GetDiagnostics().DroppedMessages`.
- `Block`: waits for room, without using the CPU. No message is lost, but a slow writer slows the application down.

The last eighth of the queue is reserved for messages of level `Warn` and above, so that a flood of less important messages
does not push them out. A dropped message leaves a gap in `LogMessage.SequenceId`.

## 4. Structured values and scopes

Per-message structured data:

```csharp
using var properties = new LogProperties
{
    ("requestId", 1423),
    ("tenant", "alpha")
};

logger.Info(properties, "Processing request");
```

Scoped contextual data:

```csharp
using (logger.BeginScope(new LogProperties { ("traceId", "abc-123") }))
{
    logger.Info("Inside request scope");
}
```

See [Messages, Properties and Scopes](messages.md).

## 5. Terminal output (optional)

```csharp
using XenoAtom.Logging;
using XenoAtom.Logging.Writers;

var config = new LogManagerConfig
{
    RootLogger =
    {
        Writers =
        {
            new TerminalLogWriter()
        }
    }
};

LogManager.Initialize(config);
LogManager.GetLogger("App").InfoMarkup("[green]ready[/]");
LogManager.Shutdown();
```

See [Terminal Integration](terminal.md) for styling, markup, and `LogControl`.

## 6. What to read next

- [User Guide](readme.md)
- [Migration from Microsoft.Extensions.Logging](microsoft-extensions-logging.md)
- [Log Formatters](log-formatter.md)
- [File and JSON Writers](file-writer.md)
