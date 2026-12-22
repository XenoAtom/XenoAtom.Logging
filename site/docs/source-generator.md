---
title: "Source-generated Logging"
---

# Source-generated logging

`XenoAtom.Logging` includes source generators and analyzers embedded in the core package.

They cover these features:

- `[LogMethod]`: generates strongly-typed logging methods from message templates.
- `[LogMethodMarkup]`: same as `[LogMethod]`, but generated methods mark the message as markup.
- `[LogFormatter]`: generates high-performance text formatters from declarative templates.

## Attribute-based API

Declare static partial methods with `[LogMethod]`:

```csharp
using XenoAtom.Logging;

public static partial class AppLogs
{
    [LogMethod(LogLevel.Info, "User {userId} connected from {ip}")]
    public static partial void UserConnected(Logger logger, int userId, string ip);

    [LogMethod(LogLevel.Error, "Request {requestId} failed", EventId = 42, EventName = "RequestFailed")]
    public static partial void RequestFailed(Logger logger, Exception exception, LogProperties properties, int requestId);
}
```

Markup-aware generated methods use `[LogMethodMarkup]`:

```csharp
using XenoAtom.Logging;

public static partial class AppLogs
{
    [LogMethodMarkup(LogLevel.Info, "[green]User {userId} connected[/]")]
    public static partial void UserConnectedMarkup(Logger logger, int userId);
}
```

`[LogMethodMarkup]` requires the `XenoAtom.Logging.Terminal` package, which renders the markup.

Both kinds of generated method check the level first, then write the text and the properties directly into the message with a
[`LogMessageBuilder`](messages.md#build-a-message-piece-by-piece). The template is parsed at compile time only.

`[LogMethodMarkup]` marks the message as markup (`LogMessage.IsMarkup`) and escapes the tags in the values. Terminal writers render
the markup, and the others remove it.

## Parameters

The first parameter is the logger. The others are:

- An exception, nullable or not: it becomes the exception of the message.
- A `LogProperties`: its properties are added to the message.
- Any other parameter: it is formatted where the template uses it, and added as a typed property, even if the template does not
  use it. The name of the property is written as in the template, or else as in the signature. Set `CaptureParameters = false` on
  the attribute to have the text only.

With `UserConnected(logger, 42, "::1")` above, the text is `User 42 connected from ::1`, the properties are `userId` (an integer)
and `ip`, and `LogMessage.MessageTemplate` is `User {userId} connected from {ip}`. The template identifies the messages of the same
kind. It is not set by `[LogMethodMarkup]`.

## Message template rules

- Placeholder syntax: `{name}`, `{name,alignment}`, `{name:format}`, `{name,alignment:format}`
- Escaped braces: write two opening braces (`{` then `{`) or two closing braces (`}` then `}`).
- A placeholder has the name of a parameter. The case only matters if several parameters have this name.

The method is `static partial void`, in partial types, and can be an extension method. Generic methods and types, and `ref`, `out`,
`in`, `params` and optional parameters are not supported.

## Analyzer diagnostics

- `XLG0100`: the type of a parameter that is formatted may allocate during generated logging.
  - Preferred types: `string`, character spans, `bool`, unmanaged `ISpanFormattable` values, and `ISpanFormattable` objects.

## Generator diagnostics

- `XLG0001`: invalid `[LogMethod]` or `[LogMethodMarkup]` signature
- `XLG0002`: unsupported log level
- `XLG0003`: invalid message template
- `XLG0004`: unknown template parameter
- `XLG0005`: missing `XenoAtom.Logging.Terminal` reference for `[LogMethodMarkup]`

## Log formatters

To create custom text formatters, use `[LogFormatter]` on a `partial record` inheriting `LogFormatter`:

```csharp
using XenoAtom.Logging;

[LogFormatter("{Timestamp:HH:mm:ss} {Level,-5} {LoggerName} {Text}{? | {Exception}?}")]
public sealed partial record MyFormatter : LogFormatter;
```

See [Log Formatters](log-formatter.md) for usage, template quick reference, and generator setup guidance.
