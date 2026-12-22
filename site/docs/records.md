---
title: "Binary Records"
---

# Binary Records

A `LogMessage` only exists while writers are called. A `LogRecord` is the same message as bytes: a writer can store it, send it to
another process, and later give it to the writers of any process.

It contains the level, the name of the logger, the event id, the times, the sequence id, the thread, the text and its template, the
[typed properties](messages.md#properties), the scopes and the text of the exception. Encoding and reading allocate nothing.

## Encode a message

```csharp
public sealed class ChannelWriter(Action<ReadOnlySpan<byte>> send) : LogWriter
{
    protected override void Log(LogMessage logMessage)
    {
        Span<byte> buffer = stackalloc byte[2048];
        if (LogRecord.TryEncodeTruncated(logMessage, buffer, out var length))
        {
            send(buffer[..length]);
        }
    }
}
```

- `TryEncodeTruncated` leaves out what does not fit, starting with the end of the exception text, then the scopes, the properties and
  the text. `LogRecord.IsTruncated` tells it to the reader.
- `TryEncode` returns `false` if the buffer is too small. `GetMaxEncodedSize` gives a size that is always enough.

## Read records

`Read` gives a view over the bytes, with texts in UTF-8:

```csharp
while (LogRecord.Read(bytes, out var record, out var length) == OperationStatus.Done)
{
    Console.WriteLine($"{record.Timestamp:O} {record.Level} {Encoding.UTF8.GetString(record.Text)}");
    if (record.Properties.TryGetProperty("duration"u8, out var property) && property.TryGetValue<double>(out var duration))
    {
        // ...
    }

    bytes = bytes[length..];
}
```

The result is `NeedMoreData` when the end of the record is missing, and `InvalidData` when the bytes are not a record.

## Dispatch a record

A dispatched record goes through levels, filters and writers like a local message. It keeps its original times, sequence id and thread.

```csharp
// A record of another process: this process chooses the logger and adds the identity of the sender
using var identity = new LogProperties { ("component", componentName) };
LogManager.GetLogger("apps").Dispatch(record, identity);

// A record that this application stored: the logger is the one written in the record
LogManager.Dispatch(record);
```

> [!IMPORTANT]
> `Read` checks every length, so bytes from an untrusted process are safe to read. Their content is not to be trusted: a process can
> write any logger name, time or sequence id. Take the identity of the sender from the transport. If the sender can still change the
> bytes, as with shared memory, copy them before calling `Read`.

## Compatibility

A record starts with its size and the version of its format. Fields can be added without changing this version, and older readers
ignore them. A reader returns `InvalidData` for a version that it does not know.

{.table}
| Offset | Type | Field |
|---|---|---|
| 0 | `int32` | Size of the record |
| 4 | `uint16` | Version, currently 1 |
| 6 | `uint16` | Size of the header, currently 80 |
| 8 | `uint8` | Level: 1 for `Trace` to 6 for `Fatal` |
| 9 | `uint8` | Flags: 1 for markup, 2 for truncated, 4 if there is a monotonic time |
| 10 | `uint16` | Number of scopes, at most 256 |
| 12 | `int32` | Thread id |
| 16 | `int64` | Sequence id |
| 24 | `int64` | UTC time, in ticks of 100 ns since January 1st of year 1 |
| 32 | `int64` | Monotonic time, in ticks of 100 ns |
| 40 | `int32` | Event id |
| 44 | `int32` | Number of properties |
| 48 | 8 × `int32` | Sizes in bytes of the sections that follow the header, in this order: logger name, event name, thread name, template, text, properties, scopes, exception |

Integers are in little-endian and texts in UTF-8. A property is its kind (`uint8`), the sizes of its name and of its value (two
`int32`), then both texts. A scope is the size of its properties and their number (two `int32`), then the properties.
