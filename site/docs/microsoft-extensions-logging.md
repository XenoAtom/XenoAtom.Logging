---
title: "Migration from Microsoft.Extensions.Logging"
---

# Migration from Microsoft.Extensions.Logging

This guide helps teams move from `Microsoft.Extensions.Logging` (MEL) patterns to `XenoAtom.Logging`.

## Scope of compatibility

`XenoAtom.Logging` is not a MEL provider/bridge today.  
Migration is API-level: update startup configuration and logging call sites.

## Quick mapping

{.table}
| MEL concept | XenoAtom.Logging concept |
|---|---|
| `ILogger<TCategoryName>` | `Logger` from `LogManager.GetLogger("Category")` |
| `ILoggerFactory` / provider pipeline | `LogManager.Initialize(...)` with configured writers |
| `LogLevel` | `LogLevel` |
| `EventId` | `LogEventId` |
| `BeginScope(...)` | `BeginScope(LogProperties)` |
| `LoggerMessageAttribute` | `[LogMethod]` / `[LogMethodMarkup]` |
| `appsettings` provider config | `LogManagerConfig` + code configuration |

## Minimal migration example

### MEL

```csharp
builder.Services.AddLogging(logging =>
{
    logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
    logging.AddConsole();
});
```

### XenoAtom.Logging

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
```

## Message templates and source generation

MEL `LoggerMessageAttribute`:

```csharp
[LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Processing item {ItemId}")]
public static partial void ProcessingItem(ILogger logger, int itemId);
```

XenoAtom.Logging equivalent:

```csharp
using XenoAtom.Logging;

public static partial class AppLog
{
    [LogMethod(LogLevel.Info, "Processing item {itemId}", EventId = 1)]
    public static partial void ProcessingItem(Logger logger, int itemId);
}
```

See [Source-generated Logging](source-generator.md) for full generator rules.

## Scopes and structured data

MEL scope style:

```csharp
using (_logger.BeginScope("Request {RequestId}", requestId))
{
    _logger.LogInformation("Handling request");
}
```

XenoAtom.Logging style:

```csharp
using (logger.BeginScope(new LogProperties { ("RequestId", requestId) }))
{
    logger.Info("Handling request");
}
```

Per-message properties are explicit and allocation-aware:

```csharp
using var properties = new LogProperties { ("UserId", 42), ("Feature", "checkout") };
logger.Info(properties, "Validation failed");
```

As in MEL, the parameters of a method with `[LogMethod]` are also properties. See [Messages, Properties and Scopes](messages.md).

## Async behavior differences

MEL provider behavior depends on each provider implementation.  
`XenoAtom.Logging` exposes explicit async queue settings:

- `InitializeForAsync(config)`
- `AsyncLogMessageQueueCapacity`
- `OverflowMode` (`Drop`, `DropAndNotify`, `Block`)
- `AsyncBatchSize`, `AsyncFlushInterval` and `AsyncFlushOnIdle`
- `ErrorHandler` (also used in synchronous mode)

Use `Block` when correctness is more important than producer latency.

## Recommended migration strategy

1. Introduce `LogManager` startup/shutdown lifecycle.
2. Replace logger injection with `Logger` access (`LogManager.GetLogger(...)`) at app entry points/services.
3. Migrate high-traffic logs first to `[LogMethod]` / `[LogMethodMarkup]` or interpolated APIs.
4. Move sinks to `FileLogWriter`/`JsonFileLogWriter`/`TerminalLogWriter` as needed.
5. Validate throughput and behavior with [Benchmarks](benchmarks.md) and app-specific load tests.

## Common pitfalls

- Forgetting `LogManager.Shutdown()` on process exit (can lose buffered writes).
- Using `Drop` overflow in critical audit paths.
- Mutating config/filter collections from multiple threads without synchronization.

See [Thread Safety](thread-safety.md) and [Flush, Shutdown and Failures](shutdown.md) for operational guidance.
