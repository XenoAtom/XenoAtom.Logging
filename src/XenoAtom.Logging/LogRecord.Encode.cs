// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers.Binary;
using System.Text.Unicode;

namespace XenoAtom.Logging;

public readonly ref partial struct LogRecord
{
    // The most bytes that a UTF-16 character takes in UTF-8. A surrogate pair takes four bytes for two characters.
    private const int MaxBytesPerChar = 3;

    /// <summary>
    /// Gets a size that is always enough to encode a message, which is quick to compute but can be three times too large.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <returns>The size in bytes.</returns>
    /// <exception cref="OverflowException">The upper bound exceeds <see cref="int.MaxValue"/>.</exception>
    public static int GetMaxEncodedSize(LogMessage message)
    {
        var charCount = (long)message.LoggerName.Length + (message.EventId.Name?.Length ?? 0) + message.ThreadName.Length +
                        (message.MessageTemplate?.Length ?? 0) + message.Text.Length + (message.ExceptionText?.Length ?? 0);
        var size = Layout.HeaderSize + (charCount * MaxBytesPerChar) + GetMaxSize(message.Properties);
        for (var scope = GetEncodableScope(message.Scope.Innermost); scope is not null; scope = scope.Parent)
        {
            size += LogRecordEncoding.ScopeHeaderSize + GetMaxSize(scope.Properties);
        }

        return checked((int)size);

        static long GetMaxSize(LogPropertiesReader properties)
        {
            var charCount = (properties.Payload.Length - ((long)properties.Count * LogPropertiesEncoding.HeaderSize)) / sizeof(char);
            return ((long)properties.Count * LogRecordEncoding.PropertyHeaderSize) + (charCount * MaxBytesPerChar);
        }
    }

    /// <summary>
    /// Encodes a message into a caller-provided buffer.
    /// </summary>
    /// <param name="message">The message. Its attachment is not encoded, except the text of an exception.</param>
    /// <param name="destination">The buffer that receives the record.</param>
    /// <param name="bytesWritten">The size of the record, or zero.</param>
    /// <returns><see langword="true"/>, or <see langword="false"/> if <paramref name="destination"/> is too small.</returns>
    /// <remarks>
    /// A record contains at most 256 scopes: the innermost ones after them are always left out.
    /// Encoding allocates no buffers, but computing <see cref="LogMessage.ExceptionText"/> for the first time may allocate.
    /// Invalid UTF-16 is replaced with U+FFFD. On failure, the destination's content is unspecified.
    /// </remarks>
    public static bool TryEncode(LogMessage message, Span<byte> destination, out int bytesWritten)
        => Encode(message, destination, canTruncate: false, out bytesWritten);

    /// <summary>
    /// Encodes a message, and leaves out what does not fit into the buffer.
    /// </summary>
    /// <param name="message">The message. Its attachment is not encoded, except the text of an exception.</param>
    /// <param name="destination">The buffer that receives the record.</param>
    /// <param name="bytesWritten">The size of the record, or zero.</param>
    /// <returns>
    /// <see langword="true"/>, or <see langword="false"/> if <paramref name="destination"/> is smaller than <see cref="MinimumSize"/>.
    /// </returns>
    /// <remarks>
    /// The exception is shortened first, then come the scopes, the properties and the text. <see cref="IsTruncated"/> tells that
    /// something is missing. Only whole UTF-8 characters and whole properties are retained. Earlier metadata fields can also
    /// be shortened if necessary. Computing exception text for the first time may allocate.
    /// </remarks>
    public static bool TryEncodeTruncated(LogMessage message, Span<byte> destination, out int bytesWritten)
        => Encode(message, destination, canTruncate: true, out bytesWritten);

    private static bool Encode(LogMessage message, Span<byte> destination, bool canTruncate, out int bytesWritten)
    {
        bytesWritten = 0;
        if (destination.Length < Layout.HeaderSize)
        {
            return false;
        }

        var encoder = new Encoder(destination[Layout.HeaderSize..]);
        var lengths = new Lengths
        {
            LoggerName = encoder.WriteText(message.LoggerName),
            EventName = encoder.WriteText(message.EventId.Name),
            ThreadName = encoder.WriteText(message.ThreadName),
            MessageTemplate = encoder.WriteText(message.MessageTemplate),
            Text = encoder.WriteText(message.Text),
            Properties = encoder.WriteProperties(message.Properties, out var propertyCount),
            Scopes = encoder.WriteScopes(message.Scope.Innermost, out var scopeCount),
            ExceptionText = encoder.IsTruncated ? 0 : encoder.WriteText(message.ExceptionText),
        };

        if (encoder.IsTruncated && !canTruncate)
        {
            return false;
        }

        var flags = (message.IsMarkup ? Flags.IsMarkup : 0) |
                    (message.IsTruncated || encoder.IsTruncated || message.Scope.Count > LogRecordEncoding.MaxScopeCount ? Flags.IsTruncated : 0) |
                    (message.MonotonicTime.HasValue ? Flags.HasMonotonicTime : 0) |
                    (message.EventId.Name is not null ? Flags.HasEventName : 0) |
                    (message.MessageTemplate is not null ? Flags.HasMessageTemplate : 0) |
                    (message.Exception is not null || message.ExceptionText is not null ? Flags.HasExceptionText : 0);
        var size = Layout.HeaderSize + encoder.Position;
        BinaryPrimitives.WriteInt32LittleEndian(destination, size);
        BinaryPrimitives.WriteUInt16LittleEndian(destination[Layout.Version..], CurrentVersion);
        BinaryPrimitives.WriteUInt16LittleEndian(destination[Layout.HeaderSizeField..], Layout.HeaderSize);
        destination[Layout.Level] = (byte)message.Level;
        destination[Layout.Flags] = (byte)flags;
        BinaryPrimitives.WriteUInt16LittleEndian(destination[Layout.ScopeCount..], (ushort)scopeCount);
        BinaryPrimitives.WriteInt32LittleEndian(destination[Layout.ThreadId..], message.ThreadId);
        BinaryPrimitives.WriteInt64LittleEndian(destination[Layout.SequenceId..], message.SequenceId);
        BinaryPrimitives.WriteInt64LittleEndian(destination[Layout.Timestamp..], message.Timestamp.Ticks);
        BinaryPrimitives.WriteInt64LittleEndian(destination[Layout.MonotonicTime..], message.MonotonicTime.GetValueOrDefault().Ticks);
        BinaryPrimitives.WriteInt32LittleEndian(destination[Layout.EventId..], message.EventId.Id);
        BinaryPrimitives.WriteInt32LittleEndian(destination[Layout.PropertyCount..], propertyCount);
        lengths.Write(destination);
        bytesWritten = size;
        return true;
    }

    private static LogScopeNode? GetEncodableScope(LogScopeNode? innermost)
    {
        while (innermost is { Depth: > LogRecordEncoding.MaxScopeCount })
        {
            innermost = innermost.Parent;
        }

        return innermost;
    }

    /// <summary>
    /// Writes the sections of a record. Once something does not fit, nothing more is written.
    /// </summary>
    private ref struct Encoder(Span<byte> destination)
    {
        private readonly Span<byte> _destination = destination;

        public int Position { get; private set; }

        public bool IsTruncated { get; private set; }

        public int WriteText(ReadOnlySpan<char> text)
        {
            if (text.IsEmpty || IsTruncated)
            {
                IsTruncated |= !text.IsEmpty;
                return 0;
            }

            // Only whole characters are written
            var status = Utf8.FromUtf16(text, _destination[Position..], out _, out var length, replaceInvalidSequences: true);
            IsTruncated = status != System.Buffers.OperationStatus.Done;
            Position += length;
            return length;
        }

        public int WriteProperties(LogPropertiesReader properties, out int count)
        {
            var start = Position;
            count = 0;
            foreach (var property in properties)
            {
                var entryStart = Position;
                if (IsTruncated || _destination.Length - entryStart < LogRecordEncoding.PropertyHeaderSize)
                {
                    IsTruncated = true;
                    break;
                }

                Position += LogRecordEncoding.PropertyHeaderSize;
                var nameLength = WriteText(property.Name);
                var valueLength = WriteText(property.Value);
                if (IsTruncated)
                {
                    // A part of a value could be taken for the value
                    Position = entryStart;
                    break;
                }

                LogRecordEncoding.WritePropertyHeader(_destination[entryStart..], nameLength, valueLength, property.Kind);
                count++;
            }

            return Position - start;
        }

        public int WriteScopes(LogScopeNode? innermost, out int count)
        {
            var start = Position;
            count = 0;
            innermost = GetEncodableScope(innermost);
            if (innermost is not null)
            {
                WriteScope(innermost, ref count);
            }

            return Position - start;
        }

        private void WriteScope(LogScopeNode scope, ref int count)
        {
            // From the outermost to the innermost. The maximum number of scopes bounds the recursion.
            if (scope.Parent is { } parent)
            {
                WriteScope(parent, ref count);
            }

            if (IsTruncated || _destination.Length - Position < LogRecordEncoding.ScopeHeaderSize)
            {
                IsTruncated = true;
                return;
            }

            var scopeStart = Position;
            Position += LogRecordEncoding.ScopeHeaderSize;
            var length = WriteProperties(scope.Properties, out var propertyCount);
            LogRecordEncoding.WriteScopeHeader(_destination[scopeStart..], length, propertyCount);
            count++;
        }
    }
}
