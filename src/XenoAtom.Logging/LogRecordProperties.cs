// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Unicode;

namespace XenoAtom.Logging;

/// <summary>
/// The properties of a <see cref="LogRecord"/> or of one of its scopes.
/// </summary>
public readonly ref struct LogRecordProperties
{
    private readonly ReadOnlySpan<byte> _payload;

    internal LogRecordProperties(ReadOnlySpan<byte> payload, int count)
    {
        _payload = payload;
        Count = count;
    }

    /// <summary>
    /// Gets the number of properties.
    /// </summary>
    public int Count { get; }

    /// <summary>
    /// Finds the first property with a name.
    /// </summary>
    /// <param name="utf8Name">The name.</param>
    /// <param name="property">The property.</param>
    /// <returns><see langword="true"/> if the property exists; otherwise <see langword="false"/>.</returns>
    public bool TryGetProperty(ReadOnlySpan<byte> utf8Name, out LogRecordProperty property)
    {
        foreach (var candidate in this)
        {
            if (candidate.Name.SequenceEqual(utf8Name))
            {
                property = candidate;
                return true;
            }
        }

        property = default;
        return false;
    }

    /// <summary>
    /// Gets an enumerator of the properties.
    /// </summary>
    /// <returns>The enumerator.</returns>
    public Enumerator GetEnumerator() => new(_payload);

    /// <summary>
    /// Checks the lengths, UTF-8 and scalar syntax before the properties can reach a formatter.
    /// </summary>
    internal bool IsValid()
    {
        var payload = _payload;
        if ((uint)Count > (uint)(payload.Length / LogRecordEncoding.PropertyHeaderSize))
        {
            return false;
        }

        for (var count = 0; count < Count; count++)
        {
            if (!LogRecordEncoding.TryReadProperty(ref payload, out var property) ||
                !Utf8.IsValid(property.Name) || !Utf8.IsValid(property.Value) ||
                !LogRecordEncoding.IsValueValid(property.Value, property.Kind))
            {
                return false;
            }
        }

        return payload.IsEmpty;
    }

    /// <summary>
    /// An enumerator of the properties of a record.
    /// </summary>
    public ref struct Enumerator
    {
        private ReadOnlySpan<byte> _remaining;
        private LogRecordProperty _current;

        internal Enumerator(ReadOnlySpan<byte> payload)
        {
            _remaining = payload;
        }

        /// <summary>
        /// Gets the current property.
        /// </summary>
        public readonly LogRecordProperty Current => _current;

        /// <summary>
        /// Moves to the next property.
        /// </summary>
        /// <returns><see langword="true"/> when a property is available; otherwise <see langword="false"/>.</returns>
        public bool MoveNext() => LogRecordEncoding.TryReadProperty(ref _remaining, out _current);
    }
}

/// <summary>
/// A property of a <see cref="LogRecord"/>.
/// </summary>
public readonly ref struct LogRecordProperty
{
    internal LogRecordProperty(ReadOnlySpan<byte> name, ReadOnlySpan<byte> value, LogPropertyKind kind)
    {
        Name = name;
        Value = value;
        Kind = kind;
    }

    /// <summary>
    /// Gets the name in UTF-8, empty for an unnamed property.
    /// </summary>
    public ReadOnlySpan<byte> Name { get; }

    /// <summary>
    /// Gets the text of the value in UTF-8.
    /// </summary>
    public ReadOnlySpan<byte> Value { get; }

    /// <summary>
    /// Gets the kind of value that <see cref="Value"/> represents. Unknown kinds are read as <see cref="LogPropertyKind.Text"/>.
    /// </summary>
    /// <remarks>
    /// Numeric, boolean and null syntax is validated by <see cref="LogRecord.Read(ReadOnlySpan{byte}, out LogRecord, out int)"/>. Use <see cref="TryGetValue{T}"/>
    /// to check the range or format required by a particular type.
    /// </remarks>
    public LogPropertyKind Kind { get; }

    /// <summary>
    /// Reads the value as a type, such as <see cref="int"/>, <see cref="bool"/> or <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <typeparam name="T">The type to read.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> if the value is not null and its text represents a <typeparamref name="T"/>.</returns>
    public bool TryGetValue<T>([MaybeNullWhen(false)] out T value) where T : ISpanParsable<T>
    {
        const int maxStackLength = 256;
        if (Kind == LogPropertyKind.Null)
        {
            value = default;
            return false;
        }

        char[]? rentedText = null;
        var text = Value.Length <= maxStackLength ? stackalloc char[maxStackLength] : rentedText = ArrayPool<char>.Shared.Rent(Value.Length);
        try
        {
            var length = Encoding.UTF8.GetChars(Value, text);
            return T.TryParse(text[..length], CultureInfo.InvariantCulture, out value);
        }
        finally
        {
            if (rentedText is not null)
            {
                ArrayPool<char>.Shared.Return(rentedText);
            }
        }
    }
}

/// <summary>
/// The scopes of a <see cref="LogRecord"/>, from the outermost to the innermost.
/// </summary>
public readonly ref struct LogRecordScopes
{
    private readonly ReadOnlySpan<byte> _payload;

    internal LogRecordScopes(ReadOnlySpan<byte> payload, int count)
    {
        _payload = payload;
        Count = count;
    }

    /// <summary>
    /// Gets the number of scopes.
    /// </summary>
    public int Count { get; }

    /// <summary>
    /// Gets an enumerator of the scopes.
    /// </summary>
    /// <returns>The enumerator.</returns>
    public Enumerator GetEnumerator() => new(_payload);

    /// <summary>
    /// Checks all the lengths, so that an enumeration cannot fail.
    /// </summary>
    internal bool IsValid()
    {
        if ((uint)Count > LogRecordEncoding.MaxScopeCount || Count > _payload.Length / LogRecordEncoding.ScopeHeaderSize)
        {
            return false;
        }

        var payload = _payload;
        for (var count = 0; count < Count; count++)
        {
            if (!LogRecordEncoding.TryReadScope(ref payload, out var properties) || !properties.IsValid())
            {
                return false;
            }
        }

        return payload.IsEmpty;
    }

    /// <summary>
    /// An enumerator of the scopes of a record.
    /// </summary>
    public ref struct Enumerator
    {
        private ReadOnlySpan<byte> _remaining;
        private LogRecordProperties _current;

        internal Enumerator(ReadOnlySpan<byte> payload)
        {
            _remaining = payload;
        }

        /// <summary>
        /// Gets the properties of the current scope.
        /// </summary>
        public readonly LogRecordProperties Current => _current;

        /// <summary>
        /// Moves to the next scope.
        /// </summary>
        /// <returns><see langword="true"/> when a scope is available; otherwise <see langword="false"/>.</returns>
        public bool MoveNext() => LogRecordEncoding.TryReadScope(ref _remaining, out _current);
    }
}

/// <summary>
/// The layout of the properties and of the scopes of a <see cref="LogRecord"/>.
/// </summary>
internal static class LogRecordEncoding
{
    /// <summary>The kind, then the lengths of the name and of the value, which follow.</summary>
    public const int PropertyHeaderSize = sizeof(byte) + (2 * sizeof(int));

    /// <summary>A limit for the code that visits scopes, as records can come from an untrusted source.</summary>
    public const int MaxScopeCount = 256;

    /// <summary>The size of the properties, which follow, then their number.</summary>
    public const int ScopeHeaderSize = 2 * sizeof(int);

    public static void WritePropertyHeader(Span<byte> destination, int nameLength, int valueLength, LogPropertyKind kind)
    {
        destination[0] = (byte)kind;
        BinaryPrimitives.WriteInt32LittleEndian(destination[1..], nameLength);
        BinaryPrimitives.WriteInt32LittleEndian(destination[5..], valueLength);
    }

    public static bool TryReadProperty(scoped ref ReadOnlySpan<byte> source, out LogRecordProperty property)
    {
        property = default;
        if (source.Length < PropertyHeaderSize)
        {
            return false;
        }

        // A later version can add kinds
        var kind = source[0] <= (byte)LogPropertyKind.Guid ? (LogPropertyKind)source[0] : LogPropertyKind.Text;
        var nameLength = BinaryPrimitives.ReadUInt32LittleEndian(source[1..]);
        var valueLength = BinaryPrimitives.ReadUInt32LittleEndian(source[5..]);
        var content = source[PropertyHeaderSize..];
        if ((ulong)nameLength + valueLength > (ulong)content.Length)
        {
            return false;
        }

        property = new LogRecordProperty(content[..(int)nameLength], content.Slice((int)nameLength, (int)valueLength), kind);
        source = content[(int)(nameLength + valueLength)..];
        return true;
    }

    public static bool IsValueValid(ReadOnlySpan<byte> value, LogPropertyKind kind)
    {
        switch (kind)
        {
            case LogPropertyKind.Null:
                return value.SequenceEqual("null"u8);
            case LogPropertyKind.Boolean:
                return value.SequenceEqual("True"u8) || value.SequenceEqual("False"u8) ||
                       value.SequenceEqual("true"u8) || value.SequenceEqual("false"u8);
            case LogPropertyKind.FloatingPoint:
                if (value.SequenceEqual("NaN"u8) || value.SequenceEqual("Infinity"u8) || value.SequenceEqual("-Infinity"u8))
                {
                    return true;
                }

                break;
            case LogPropertyKind.Integer:
            case LogPropertyKind.Decimal:
                break;
            default:
                return true;
        }

        // JSON number syntax, without imposing a machine-sized range on integers or exponents.
        var position = 0;
        if (!value.IsEmpty && value[0] == '-') position++;
        if (position == value.Length) return false;
        if (value[position] == '0')
        {
            position++;
        }
        else
        {
            if (value[position] is < (byte)'1' or > (byte)'9') return false;
            while (position < value.Length && IsDigit(value[position])) position++;
        }

        if (kind != LogPropertyKind.Integer)
        {
            if (position < value.Length && value[position] == '.')
            {
                var start = ++position;
                while (position < value.Length && IsDigit(value[position])) position++;
                if (position == start) return false;
            }

            if (position < value.Length && value[position] is (byte)'e' or (byte)'E')
            {
                position++;
                if (position < value.Length && value[position] is (byte)'+' or (byte)'-') position++;
                var start = position;
                while (position < value.Length && IsDigit(value[position])) position++;
                if (position == start) return false;
            }
        }

        return position == value.Length;

        static bool IsDigit(byte character) => character is >= (byte)'0' and <= (byte)'9';
    }

    public static void WriteScopeHeader(Span<byte> destination, int length, int propertyCount)
    {
        BinaryPrimitives.WriteInt32LittleEndian(destination, length);
        BinaryPrimitives.WriteInt32LittleEndian(destination[sizeof(int)..], propertyCount);
    }

    public static bool TryReadScope(scoped ref ReadOnlySpan<byte> source, out LogRecordProperties properties)
    {
        properties = default;
        if (source.Length < ScopeHeaderSize)
        {
            return false;
        }

        var length = BinaryPrimitives.ReadInt32LittleEndian(source);
        var propertyCount = BinaryPrimitives.ReadInt32LittleEndian(source[sizeof(int)..]);
        var content = source[ScopeHeaderSize..];
        if ((uint)length > (uint)content.Length)
        {
            return false;
        }

        properties = new LogRecordProperties(content[..length], propertyCount);
        source = content[length..];
        return true;
    }
}
