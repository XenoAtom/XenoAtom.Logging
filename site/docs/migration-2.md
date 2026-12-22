---
title: "Migration from 1.x to 2.0"
---

# Migration from 1.x to 2.0

Version 2.0 makes logging reliable when writers fail, are slow or are replaced, and gives messages typed properties. Most
applications only need to recompile. This page lists what can need a change.

## Log calls

**Properties come before the message.** In 1.x, the overloads with a string took the properties last, unlike the others. Worse,
`logger.Info(properties, "text")` compiled but made the properties an *attachment*, so they were lost. The order is now the same
everywhere: event id, attachment, properties, message.

{.table}
| 1.x | 2.0 |
|---|---|
| `logger.Info("text", properties)` | `logger.Info(properties, "text")` |
| `logger.Error(eventId, exception, "text", properties)` | `logger.Error(eventId, exception, properties, "text")` |

The compiler reports the calls to change. Arguments must come before an interpolated message, even if they are named.

**Markup methods work as the plain ones.** `InfoMarkup($"...")` and the others now evaluate their values only if the level is
enabled, format them with the invariant culture and never throw because a value fails to format. What can need a change:

- The attachment comes before the properties: `logger.InfoMarkup(properties, attachment, "text")` becomes
  `logger.InfoMarkup(attachment, properties, "text")`.
- The message parameter is named `msg` instead of `markupMessage`.
- A value can only have one of the [types that plain methods accept](messages.md#log-methods). Call `ToString()` on the others.
- Constants are escaped too: `$"{Tag}ready[/]"` with `const string Tag = "[green]"` now writes the tag as text.
- `LogMarkup` logs nothing for `LogLevel.All` and `LogLevel.None`, instead of throwing.

**`[LogMethod]` adds its parameters as properties.** Set `CaptureParameters = false` on the attribute to keep the previous
behavior. See [Source-generated Logging](source-generator.md).

**A nullable `Exception?` parameter of `[LogMethod]` is the exception of the message.** It was ignored in 1.x.

## Writers and formatters

{.table}
| 1.x | 2.0 |
|---|---|
| `logMessage.Thread.ManagedThreadId` | `logMessage.ThreadId` |
| `logMessage.Thread.Name` | `logMessage.ThreadName` |
| `logMessage.Exception?.ToString()` | `logMessage.ExceptionText`, computed once for all writers |

`JsonLogFormatter` writes numbers, booleans and null values of properties as such, and not as strings any more. Set
`JsonLogFormatterOptions.UseTypedPropertyValues` to `false` to keep strings. The ECS profile always writes strings.

The text of a date in a property is now in the ISO 8601 format.

`FileLogWriter` opens its file with `FileShare.Read` instead of `ReadWrite`: on Windows, a second process that logs to the same
file gets an exception, and does not overwrite the messages of the first one any more. Other systems need `FileShare.None` for
that. Give each process its own file.

When `FileLogWriter` cannot archive its file, it reports the error and continues to write to the same file. In 1.x, the message was lost.
With a custom `ArchiveFileNameFormatter`, see the [names that retention recognizes](file-writer.md#rolling-and-retention).

## Scopes

A scope that ends before an inner one is removed as soon as the inner one ends. In 1.x it stayed active until it was disposed again.
A task that was started in a scope stays in it, even after the scope ends.

## Failures, flush and shutdown

- A failing writer never affects the caller nor the other writers, in synchronous mode too. Exceptions go to
  `LogManagerConfig.ErrorHandler`.
- `LogManager.Shutdown()` waits for queued messages for a bounded time and reports those that are lost.

See [Flush, Shutdown and Failures](shutdown.md).
