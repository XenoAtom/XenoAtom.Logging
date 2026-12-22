// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Buffers.Binary;

namespace XenoAtom.Logging;

/// <summary>
/// A log message in a binary form, to store it or to send it to another process.
/// </summary>
/// <remarks>
/// <para>
/// A writer encodes messages with <see cref="TryEncode"/>. <see cref="Read"/> gives a view over the bytes, without copying them,
/// and <see cref="Logger.Dispatch(LogRecord, LogProperties)"/> gives the record to the writers of this process.
/// </para>
/// <para>
/// <see cref="Read"/> checks all lengths, so bytes from an untrusted source are safe to read. What they say is not to be trusted:
/// any process can claim any <see cref="LoggerName"/>, <see cref="Timestamp"/> or <see cref="SequenceId"/>. If another process can
/// change the bytes at any time, as with shared memory, copy them before calling <see cref="Read"/>.
/// </para>
/// <para>
/// Texts are in UTF-8 and integers in little-endian. A record starts with its size, so records can follow each other in a file or
/// a buffer. A later version of the library can add fields that this version ignores.
/// </para>
/// </remarks>
public readonly ref partial struct LogRecord
{
    /// <summary>
    /// The version of the format that this library writes.
    /// </summary>
    public const int CurrentVersion = 1;

    /// <summary>
    /// The size in bytes of a record without any text, which is the smallest one.
    /// </summary>
    public const int MinimumSize = Layout.HeaderSize;

    private readonly ReadOnlySpan<byte> _properties;
    private readonly ReadOnlySpan<byte> _scopes;
    private readonly int _propertyCount;
    private readonly int _scopeCount;
    private readonly Flags _flags;
    private readonly long _monotonicTicks;

    private LogRecord(ReadOnlySpan<byte> bytes, ReadOnlySpan<byte> sections, Lengths lengths)
    {
        Bytes = bytes;
        Level = (LogLevel)bytes[Layout.Level];
        _flags = (Flags)bytes[Layout.Flags];
        _scopeCount = BinaryPrimitives.ReadUInt16LittleEndian(bytes[Layout.ScopeCount..]);
        ThreadId = BinaryPrimitives.ReadInt32LittleEndian(bytes[Layout.ThreadId..]);
        SequenceId = BinaryPrimitives.ReadInt64LittleEndian(bytes[Layout.SequenceId..]);
        Timestamp = new DateTime(BinaryPrimitives.ReadInt64LittleEndian(bytes[Layout.Timestamp..]), DateTimeKind.Utc);
        _monotonicTicks = BinaryPrimitives.ReadInt64LittleEndian(bytes[Layout.MonotonicTime..]);
        EventId = BinaryPrimitives.ReadInt32LittleEndian(bytes[Layout.EventId..]);
        _propertyCount = BinaryPrimitives.ReadInt32LittleEndian(bytes[Layout.PropertyCount..]);

        LoggerName = Take(ref sections, lengths.LoggerName);
        EventName = Take(ref sections, lengths.EventName);
        ThreadName = Take(ref sections, lengths.ThreadName);
        MessageTemplate = Take(ref sections, lengths.MessageTemplate);
        Text = Take(ref sections, lengths.Text);
        _properties = Take(ref sections, lengths.Properties);
        _scopes = Take(ref sections, lengths.Scopes);
        ExceptionText = Take(ref sections, lengths.ExceptionText);

        static ReadOnlySpan<byte> Take(scoped ref ReadOnlySpan<byte> source, int length)
        {
            var section = source[..length];
            source = source[length..];
            return section;
        }
    }

    /// <summary>
    /// Gets the bytes of this record.
    /// </summary>
    public ReadOnlySpan<byte> Bytes { get; }

    /// <summary>
    /// Gets the level of the message, always one between <see cref="LogLevel.Trace"/> and <see cref="LogLevel.Fatal"/>.
    /// </summary>
    public LogLevel Level { get; }

    /// <summary>
    /// Gets the sequence id of the message in the process that logged it.
    /// </summary>
    public long SequenceId { get; }

    /// <summary>
    /// Gets the UTC time of the message.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Gets the time of the message on a clock that never goes back, or <see langword="null"/>.
    /// </summary>
    /// <remarks>See <see cref="LogMessage.MonotonicTime"/>.</remarks>
    public TimeSpan? MonotonicTime => (_flags & Flags.HasMonotonicTime) != 0 ? new TimeSpan(_monotonicTicks) : null;

    /// <summary>
    /// Gets the identifier of the thread in the process that logged the message.
    /// </summary>
    public int ThreadId { get; }

    /// <summary>
    /// Gets the name of the thread, empty if it has none.
    /// </summary>
    public ReadOnlySpan<byte> ThreadName { get; }

    /// <summary>
    /// Gets the name of the logger.
    /// </summary>
    public ReadOnlySpan<byte> LoggerName { get; }

    /// <summary>
    /// Gets the numeric identifier of the event.
    /// </summary>
    public int EventId { get; }

    /// <summary>
    /// Gets the name of the event, empty if it has none.
    /// </summary>
    public ReadOnlySpan<byte> EventName { get; }

    /// <summary>
    /// Gets the template of the message, empty if it has none. See <see cref="LogMessage.MessageTemplate"/>.
    /// </summary>
    public ReadOnlySpan<byte> MessageTemplate { get; }

    /// <summary>
    /// Gets the text of the message.
    /// </summary>
    public ReadOnlySpan<byte> Text { get; }

    /// <summary>
    /// Gets the text of the exception, empty if there is none.
    /// </summary>
    public ReadOnlySpan<byte> ExceptionText { get; }

    /// <summary>
    /// Gets a value indicating whether <see cref="Text"/> contains markup tags.
    /// </summary>
    public bool IsMarkup => (_flags & Flags.IsMarkup) != 0;

    /// <summary>
    /// Gets a value indicating whether a part of the message is missing. See <see cref="TryEncodeTruncated"/>.
    /// </summary>
    public bool IsTruncated => (_flags & Flags.IsTruncated) != 0;

    /// <summary>
    /// Gets the properties of the message.
    /// </summary>
    public LogRecordProperties Properties => new(_properties, _propertyCount);

    /// <summary>
    /// Gets the scopes of the message, from the outermost to the innermost.
    /// </summary>
    public LogRecordScopes Scopes => new(_scopes, _scopeCount);

    /// <summary>
    /// Reads the record at the start of a buffer.
    /// </summary>
    /// <param name="source">The bytes, which can contain other records after the first one.</param>
    /// <param name="record">The record, a view over <paramref name="source"/>.</param>
    /// <param name="bytesConsumed">The size of the record, or zero.</param>
    /// <returns>
    /// <see cref="OperationStatus.Done"/>; <see cref="OperationStatus.NeedMoreData"/> if <paramref name="source"/> is empty or ends
    /// before the record does; <see cref="OperationStatus.InvalidData"/> if this is not a record or if its version is not supported.
    /// </returns>
    public static OperationStatus Read(ReadOnlySpan<byte> source, out LogRecord record, out int bytesConsumed)
    {
        record = default;
        bytesConsumed = 0;
        if (source.Length < sizeof(int))
        {
            return OperationStatus.NeedMoreData;
        }

        var size = BinaryPrimitives.ReadInt32LittleEndian(source);
        if (size < MinimumSize)
        {
            return OperationStatus.InvalidData;
        }

        // The version is checked before waiting for the end of a record that could be gigabytes away
        if (source.Length >= MinimumSize && !IsHeaderValid(source, size))
        {
            return OperationStatus.InvalidData;
        }

        if (source.Length < size)
        {
            return OperationStatus.NeedMoreData;
        }

        var bytes = source[..size];
        var sections = bytes[BinaryPrimitives.ReadUInt16LittleEndian(bytes[Layout.HeaderSizeField..])..];
        if (!Lengths.TryRead(bytes, sections.Length, out var lengths))
        {
            return OperationStatus.InvalidData;
        }

        var candidate = new LogRecord(bytes, sections, lengths);
        if (!candidate.Properties.IsValid() || !candidate.Scopes.IsValid())
        {
            return OperationStatus.InvalidData;
        }

        record = candidate;
        bytesConsumed = size;
        return OperationStatus.Done;
    }

    internal void ThrowIfDefault()
    {
        if (Bytes.IsEmpty)
        {
            throw new ArgumentException("The record is empty: it was not read by LogRecord.Read.", "record");
        }
    }

    private static bool IsHeaderValid(ReadOnlySpan<byte> source, int size)
    {
        var headerSize = BinaryPrimitives.ReadUInt16LittleEndian(source[Layout.HeaderSizeField..]);
        return BinaryPrimitives.ReadUInt16LittleEndian(source[Layout.Version..]) == CurrentVersion &&
               headerSize >= Layout.HeaderSize && headerSize <= size &&
               (LogLevel)source[Layout.Level] is >= LogLevel.Trace and <= LogLevel.Fatal &&
               (ulong)BinaryPrimitives.ReadInt64LittleEndian(source[Layout.Timestamp..]) <= (ulong)DateTime.MaxValue.Ticks;
    }

    [Flags]
    private enum Flags : byte
    {
        None = 0,
        IsMarkup = 1,
        IsTruncated = 2,
        HasMonotonicTime = 4,
    }

    /// <summary>
    /// The offsets of the fields of the header. The texts, the properties and the scopes come after it.
    /// </summary>
    private static class Layout
    {
        public const int Size = 0;
        public const int Version = 4;
        public const int HeaderSizeField = 6;
        public const int Level = 8;
        public const int Flags = 9;
        public const int ScopeCount = 10;
        public const int ThreadId = 12;
        public const int SequenceId = 16;
        public const int Timestamp = 24;
        public const int MonotonicTime = 32;
        public const int EventId = 40;
        public const int PropertyCount = 44;
        public const int Lengths = 48; // Eight integers, in the order of the sections
        public const int HeaderSize = 80;
    }

    private struct Lengths
    {
        public int LoggerName;
        public int EventName;
        public int ThreadName;
        public int MessageTemplate;
        public int Text;
        public int Properties;
        public int Scopes;
        public int ExceptionText;

        public static bool TryRead(ReadOnlySpan<byte> header, int available, out Lengths lengths)
        {
            var source = header[Layout.Lengths..];
            var remaining = available;
            lengths = default;
            return Next(ref source, ref remaining, out lengths.LoggerName) &&
                   Next(ref source, ref remaining, out lengths.EventName) &&
                   Next(ref source, ref remaining, out lengths.ThreadName) &&
                   Next(ref source, ref remaining, out lengths.MessageTemplate) &&
                   Next(ref source, ref remaining, out lengths.Text) &&
                   Next(ref source, ref remaining, out lengths.Properties) &&
                   Next(ref source, ref remaining, out lengths.Scopes) &&
                   Next(ref source, ref remaining, out lengths.ExceptionText);

            static bool Next(scoped ref ReadOnlySpan<byte> source, ref int remaining, out int length)
            {
                length = BinaryPrimitives.ReadInt32LittleEndian(source);
                source = source[sizeof(int)..];
                if ((uint)length > (uint)remaining)
                {
                    return false;
                }

                remaining -= length;
                return true;
            }
        }

        public readonly void Write(Span<byte> header)
        {
            var destination = header[Layout.Lengths..];
            ReadOnlySpan<int> values = [LoggerName, EventName, ThreadName, MessageTemplate, Text, Properties, Scopes, ExceptionText];
            for (var i = 0; i < values.Length; i++)
            {
                BinaryPrimitives.WriteInt32LittleEndian(destination[(i * sizeof(int))..], values[i]);
            }
        }
    }
}
