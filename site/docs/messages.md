---
title: "Messages, Properties and Scopes"
---

# Messages, Properties and Scopes

A log message has a text, and optionally an event id, an attachment such as an exception, and named properties.

## Log methods

Each level has the same overloads, always in this order: event id, attachment, properties, message.

```csharp
logger.Info("Service started");
logger.Info($"User {userId} connected in {elapsed.TotalMilliseconds:F1} ms");
logger.Error(exception, $"Request {requestId} failed");
logger.Error(new LogEventId(42, "RequestFailed"), exception, properties, "Request failed");
```

Use `Log` when the level is only known at runtime:

```csharp
logger.Log(isRetry ? LogLevel.Warn : LogLevel.Info, $"Connecting to {host}");
```

The values of an interpolated string are formatted directly into the message, with the invariant culture. When the level is
disabled, the values are not even evaluated. A value can be a string, a boolean, a span of characters or of UTF-8 bytes, any
unmanaged type that implements `ISpanFormattable` (numbers, dates, enums, `Guid`...) or an object that implements it, such as
`IPAddress`. Reference and nullable value types can be null; a default span is empty. A value that fails to format is replaced
by `<format error: ...>` instead of throwing into the caller.

Your own code still throws: in `$"{ReadValue()}"`, an exception of `ReadValue` reaches the caller. The message is then left to the
garbage collector instead of its pool.

## Properties

`LogProperties` is a list of named values to attach to a message:

```csharp
using var properties = new LogProperties { ("orderId", 1423), ("total", 99.50m), ("express", true) };
logger.Info(properties, "Order received");
```

The log call copies the properties. Dispose them to give their buffer back: log calls with properties then allocate nothing.

Three other ways add properties without this list:

- a method with [`[LogMethod]`](source-generator.md), which adds each parameter as a property;
- `LogManagerConfig.CaptureInterpolatedValues`, which adds the values of interpolated strings. `$"User {userId} connected"` then
  has a property `userId`: the name is the expression in the source code. It is disabled by default because it copies each value;
- `LogMessageBuilder`, described below.

### Kinds of values

A property keeps the kind of its value, so that a writer can store it as it was:

```csharp
foreach (var property in logMessage.Properties)
{
    if (property.Kind == LogPropertyKind.Integer && property.TryGetValue<long>(out var number))
    {
        // ...
    }
}
```

{.table}
| `LogPropertyKind` | Types | Text in `LogProperty.Value` |
|---|---|---|
| `Text` | `string`, spans, enums and other types | the text |
| `Null` | a null string or `Nullable<T>` | `null` |
| `Boolean` | `bool` | `True` or `False` |
| `Integer` | integers from 8 to 128 bits | decimal digits |
| `FloatingPoint` | `float`, `double`, `Half` | the shortest text that gives the same value |
| `Decimal` | `decimal` | decimal digits |
| `DateTime` | `DateTime`, `DateTimeOffset` | ISO 8601 |
| `Date`, `Time` | `DateOnly`, `TimeOnly` | ISO 8601 |
| `Duration` | `TimeSpan` | constant format, such as `1.02:03:04` |
| `Guid` | `Guid` | 32 digits with hyphens |

`JsonLogFormatter` writes numbers, booleans and null as such.

## Scopes

A scope adds properties to all messages that are logged until its end, in the same asynchronous flow:

```csharp
using var scopeProperties = new LogProperties { ("traceId", "abc-123") };
using (logger.BeginScope(scopeProperties))
{
    logger.Info("Loading account");
    await LoadAsync(); // Messages of this method and of the tasks it starts are in the scope
}
```

A scope has its own copy of the properties, which never changes. If a scope ends before one that was started inside it, its
properties stay visible until the inner scope ends. A task that was started in a scope stays in it, even after the scope ends.

## Build a message piece by piece

`LogMessageBuilder` builds a message with loops and conditions, without any intermediate string:

```csharp
using var builder = new LogMessageBuilder(logger, LogLevel.Info);
if (builder.IsEnabled)
{
    builder.AppendLiteral("Devices:");
    foreach (var device in devices)
    {
        builder.AppendLiteral(" ");
        builder.AppendFormatted(device.Name);
    }

    builder.AddProperty("count", devices.Count);
    builder.Log();
}
```

`AppendFormatted` appends a value to the text, `AddProperty` adds a property, and `AppendProperty` does both. A builder that is
disposed without a call to `Log()` discards its message. Do not copy a builder.

With the constructor that has an `isMarkup` parameter, literals can contain markup tags, and tags in the values are escaped.

## Order and time of messages

- `SequenceId` increases with each enabled log call, before the message is queued. A message that was dropped leaves a gap.
- `Timestamp` is the UTC time of the log call. It can go back when the clock of the system is adjusted.
- `MonotonicTime` never goes back. Set `LogManagerConfig.IncludeMonotonicTime` to have it: it reads a second clock for each message.

## Read messages in a writer

A `LogWriter` receives a `LogMessage`, which is only valid during the call: copy what you keep.

```csharp
public sealed class CountingWriter : LogWriter
{
    public Dictionary<string, int> Templates { get; } = [];

    protected override void Log(LogMessage logMessage)
    {
        // All the messages of a method with [LogMethod] have the same template
        if (logMessage.MessageTemplate is { } template)
        {
            Templates[template] = Templates.GetValueOrDefault(template) + 1;
        }
    }
}
```
