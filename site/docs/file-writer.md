---
title: "File and JSON Writers"
---

# File and JSON Writers

`XenoAtom.Logging` includes production-oriented file sinks in the core package:

- `FileLogWriter`: text output with rolling/retention support.
- `JsonFileLogWriter`: JSON-lines output (`.jsonl`) for ingestion pipelines.

Both use only BCL APIs and have no external dependencies.

## Basic file logging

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
            new FileLogWriter("logs/app.log")
        }
    }
};

LogManager.Initialize(config);
```

By default, if `logs/app.log` already contains data when the writer starts, it is archived and a fresh
`logs/app.log` is created. This avoids appending a new application run to the previous run's active log.

Each process needs its own file: two processes that write to the same one overwrite each other. What protects against it depends on
the system:

- On Windows, the default `FileShare.Read` lets others read the active log, and a second writer fails to open it.
- On Linux and macOS, .NET locks a file only with `FileShare.None`. A second writer then fails to open it, and tools such as `tail`
  can still read it. With any other value, nothing stops a second writer.

## Rolling and retention

```csharp
var writer = new FileLogWriter(
    new FileLogWriterOptions("logs/app.log")
    {
        FileSizeLimitBytes = 10 * 1024 * 1024, // 10 MB
        RollingInterval = FileRollingInterval.Daily,
        RetainedFileCountLimit = 14, // defaults to 31; set null to keep indefinitely
        RollOnStartup = true,
        AutoFlush = false,
        ArchiveTimestampMode = FileArchiveTimestampMode.Utc,
        FlushToDisk = false
    });
```

Behavior:

- When the size limit is reached, the current file is archived and a new active file is created.
- When the rolling interval boundary is crossed (hour/day in UTC), the active file is archived.
- The clock decides when an interval ends, and not the time of a message: a record of another day does not roll the file.
- When `RollOnStartup` is enabled (default), existing active-file content is archived during writer construction; startup archive names use the existing file creation timestamp.
- Archived files are named `app.<yyyy-MM-dd-HH_mm_ss_fff>[.<sequence>].log` using `ArchiveTimestampMode` (`Utc` or `Local`).
- Retention deletes oldest archives beyond `RetainedFileCountLimit`; the default keeps 31 archives. Built-in names are ordered
  by timestamp and numeric sequence, and only valid archive names are considered. Set `RetainedFileCountLimit = null` to disable cleanup.
- `FlushToDisk = true` forces durable `FileStream.Flush(true)` for crash-critical workloads.

## Custom archive file names

You can customize rolling archive names with `FileLogWriterOptions.ArchiveFileNameFormatter`.

```csharp
var writer = new FileLogWriter(
    new FileLogWriterOptions("logs/output.txt")
    {
        RollingInterval = FileRollingInterval.Daily,
        ArchiveFileNameFormatter = FileArchiveFileNameFormatters.DateTime
    });
```

This produces names like `output.2026-02-19-19_16_03.txt`.

Built-in helpers:

- `FileArchiveFileNameFormatters.Default` (default behavior, e.g. `output.2026-02-19-19_16_03_123.txt`)
- `FileArchiveFileNameFormatters.Compact` (legacy compact format, e.g. `output.20260219191603123.txt`)
- `FileArchiveFileNameFormatters.DateTime`
- `FileArchiveFileNameFormatters.DateTimeWithMilliseconds`

You can also provide your own callback:

```csharp
ArchiveFileNameFormatter = context =>
    $"{context.BaseFileName}.{context.Timestamp:yyyy-MM-dd-HH_mm_ss}{context.Extension}";
```

Guidelines:

- Return a file **name**, not a path.
- Keep names in the same directory as the active file.
- Include `context.Sequence` (or allow suffixing) to avoid archive-name collisions.
- Start the name with `context.BaseFileName` and a dot, and end it with `context.Extension`: retention deletes the files with such
  names, sorted by name. Another log in the same directory must not match, as `app.web.log` would for `app.log`. Built-in formatters
  instead match their complete timestamp-and-sequence format.

## JSON-lines logging

```csharp
var writer = new JsonFileLogWriter(
    new FileLogWriterOptions("logs/app.jsonl")
    {
        RollingInterval = FileRollingInterval.Daily,
        RetainedFileCountLimit = 7
    });
```

`JsonFileLogWriter` emits one JSON object per line and includes:

- `timestamp`, `level`, `logger`, `message`, `threadId`
- `eventId` (`id`, `name`) when present
- `exception` when present
- `properties` and `scopes` arrays (unless disabled in custom formatter usage). Values that are numbers, booleans or null are
  written as such, and others as strings. Set `UseTypedPropertyValues = false` to have strings only
- `messageTemplate` for messages of `[LogMethod]` methods, when `IncludeMessageTemplate` is set

By default, JSON lines are terminated with `\n` (JSONL-friendly), independent of platform newline conventions.

You can pass `JsonLogFormatterOptions` directly to `JsonFileLogWriter`:

```csharp
using XenoAtom.Logging.Formatters;

var writer = new JsonFileLogWriter(
    new FileLogWriterOptions("logs/app.jsonl")
    {
        RollingInterval = FileRollingInterval.Daily
    },
    new JsonLogFormatterOptions
    {
        SchemaProfile = JsonLogSchemaProfile.ElasticCommonSchema,
        IncludeException = true,
        IncludeScopes = false
    });
```

`FieldNamingPolicy` applies only to `JsonLogSchemaProfile.Default`. ECS output uses fixed field names, and always writes the
values of properties as strings.

## Advanced formatter customization

`FileLogWriter` uses `StandardLogFormatter` by default. You can replace it:

```csharp
var options = new FileLogWriterOptions("logs/app.log")
{
    Formatter = new JsonLogFormatter(includeProperties: true, includeScopes: true)
};
var writer = new FileLogWriter(options);
```

For template-based text formatters (`StandardLogFormatter`, `CompactLogFormatter`, `DetailedLogFormatter`, and custom `[LogFormatter]` records), see [Log Formatters](log-formatter.md).

## Failure handling policy

`FileLogWriter` supports explicit failure handling for write/roll I/O errors:

```csharp
var options = new FileLogWriterOptions("logs/app.log")
{
    FailureMode = FileLogWriterFailureMode.Retry,
    RetryCount = 5,
    RetryDelay = TimeSpan.FromMilliseconds(100),
    FailureHandler = context =>
    {
        Console.WriteLine(
            $"File log failure on {context.FilePath}. " +
            $"Attempt={context.Attempt} Retry={context.WillRetry} " +
            $"Error={context.Exception.Message}");
    }
};
```

Modes:

- `Throw`: report I/O failures to `LogManagerConfig.ErrorHandler`.
- `Ignore`: drop the failed write.
- `Retry`: retry, then report the failure like `Throw` when retries are exhausted.

If the file cannot be archived, the writer reports it, continues to write to the same file and tries again after one second. An
entry that was only written in part is removed before the next one, or before it is retried. With `StreamLogWriter`, it stays in the
stream.

## Operational guidance

- Use asynchronous processing (`LogManager.InitializeForAsync(config)`) for best throughput.
- Set `AutoFlush = true` only when strict durability per message is required.
- Prefer daily rolling plus size limit for long-running services.
- Keep retention finite to cap disk usage.
- Writer failures do not throw in log calls; configure `LogManagerConfig.ErrorHandler` to observe them.
- Use `LogManager.GetDiagnostics()` to monitor async queue pressure, dropped messages, and error count.
