---
title: "Flush, Shutdown and Failures"
---

# Flush, Shutdown and Failures

Logging must not be the reason why an application fails. A log call does not throw when a writer fails, when logging is
not initialized or when it was shut down.

## Flush

`LogManager.Flush()` waits until the messages already logged are written, then flushes all writers. Logging continues
during and after the call.

```csharp
if (!LogManager.Flush(TimeSpan.FromSeconds(2)))
{
    // The timeout elapsed, or a writer failed
}
```

Writers are also flushed without a call:

| Setting of `LogManagerConfig` | Default | Effect |
| --- | --- | --- |
| `FlushLevel` | `Fatal` | Flushes after each message of this level or above, in both modes |
| `FlushOnProcessExit` | `true` | Flushes when the process exits and on an unhandled exception |
| `AsyncBatchSize` | 1024 | Asynchronous mode: flushes after this number of messages, even if more are waiting |
| `AsyncFlushInterval` | 1 second | Asynchronous mode: flushes the messages written for this long |
| `AsyncFlushOnIdle` | `true` | Asynchronous mode: flushes as soon as the queue is empty |

Set `AsyncFlushOnIdle` to `false` for a writer whose flush is expensive, such as a database or a network.

In synchronous mode, writers are only flushed by `Flush()`, by `FlushLevel` and at the end, unless they flush by themselves
(see `AutoFlush` in [File and JSON Writers](file-writer.md)).

## Shutdown

`LogManager.Shutdown()` stops logging, writes the messages already logged, then flushes and disposes each writer once.

```csharp
var result = LogManager.Shutdown(TimeSpan.FromSeconds(10));
if (!result.IsComplete)
{
    Console.Error.WriteLine($"{result.LostMessages} log messages were lost");
}
```

- Without an argument, it waits for `LogManagerConfig.ShutdownTimeout` (5 seconds by default). Pass
  `Timeout.InfiniteTimeSpan` to wait for as long as it takes.
- After the timeout, the remaining messages are discarded and counted in `LogShutdownResult.LostMessages`.
- A writer is never disposed while it is in use. If one is stuck, `Shutdown` returns with `WritersClosed` set to
  `false`, and the writers are closed if it ever ends its work.
- Loggers remain valid. Their calls do nothing until the next `Initialize`, which configures them again.

```csharp
try
{
    RunApplication();
}
finally
{
    LogManager.Shutdown();
}
```

In tests, call `LogManager.Shutdown()` in both setup and cleanup to isolate their state.

## Changing writers at runtime

`LogManagerConfig.ApplyChanges()` publishes the current configuration. A writer that is no longer part of it is flushed and
disposed once the messages logged before the change are written, and `ApplyChanges` returns after that. Do not use
this writer again.

## Writer failures

A writer that throws does not prevent the other writers from receiving the message. The failure is counted
(`LogManager.GetDiagnostics().ErrorCount`, and `ErrorCount` of the writer) and reported:

```csharp
config.ErrorHandler = static error =>
    Console.Error.WriteLine($"[logging] {error.Kind} of {error.Writer}: {error.Exception.Message}");
```

The handler runs on the thread that used the writer. It can log: a failure caused by its own messages is counted, but does
not call it again.

Set `ThrowOnWriterError` to `true` to get the first exception in the log call, once all writers received the message. It only
applies to the synchronous mode, and is mostly useful in tests.

## Writers that log

A writer, or the code it calls, can log. To prevent it from feeding itself forever, a message logged while writing such a
message is dropped. In asynchronous mode, these messages are also dropped instead of waiting when the queue is full,
because the thread that would make room may be the one that waits.

A writer that calls `Flush()` gets `false`, and one that calls `Shutdown()` does not wait for the end of its own work.

See also:

- [Thread Safety](thread-safety.md)
- [Filtering and Routing](filtering.md)
