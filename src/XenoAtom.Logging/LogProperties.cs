// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Buffers.Binary;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace XenoAtom.Logging;

/// <summary>
/// A list of named values to attach to a log message or to a scope.
/// </summary>
/// <remarks>
/// <para>
/// Values are stored as text with their <see cref="LogPropertyKind"/>, without boxing. A log call copies them, so the same
/// instance can be used for several messages.
/// </para>
/// <para>
/// This type is a mutable value type that rents a buffer. Avoid copying instances after they are populated. Dispose the
/// original instance to give its buffer back, which makes log calls with properties free of allocations.
/// </para>
/// </remarks>
public struct LogProperties : IEnumerable, IDisposable
{
    private const int DefaultBufferSize = 256;
    private const int MaxFormattedValueLength = 1024 * 1024;

    private byte[]? _buffer;
    private int _byteCount;
    private int _count;

    /// <summary>
    /// Gets the number of properties in this instance.
    /// </summary>
    public readonly int Count => _count;

    internal readonly int BufferLength => _buffer?.Length ?? 0;

    /// <summary>
    /// Removes all properties, and keeps the buffer for the next ones.
    /// </summary>
    public void Reset()
    {
        _byteCount = 0;
        _count = 0;
    }

    /// <summary>
    /// Adds a named value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="item">The name and the value.</param>
    public void Add<T>((string Name, T Value) item) where T : unmanaged, ISpanFormattable
        => AddValue(item.Name, item.Value);

    /// <summary>
    /// Adds a named value that can be <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="item">The name and the value.</param>
    public void Add<T>((string Name, T? Value) item) where T : unmanaged, ISpanFormattable
        => Add(item.Name, item.Value);

    /// <summary>
    /// Adds a named boolean.
    /// </summary>
    /// <param name="item">The name and the value.</param>
    public void Add((string Name, bool Value) item)
        => Add(item.Name, item.Value);

    /// <summary>
    /// Adds a named nullable boolean.
    /// </summary>
    /// <param name="item">The name and the value.</param>
    public void Add((string Name, bool? Value) item)
        => Add(item.Name, item.Value);

    /// <summary>
    /// Adds a named string.
    /// </summary>
    /// <param name="item">The name and the value.</param>
    [OverloadResolutionPriority(1)]
    public void Add((string Name, string? Value) item)
        => Add(item.Name, item.Value);

    /// <summary>
    /// Adds a named value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public void Add<T>(string name, T value) where T : unmanaged, ISpanFormattable
        => AddValue(name, value);

    /// <summary>
    /// Adds a named value that can be <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public void Add<T>(string name, T? value) where T : unmanaged, ISpanFormattable
    {
        if (value.HasValue)
        {
            AddValue(name, value.GetValueOrDefault());
        }
        else
        {
            AddNull(name);
        }
    }

    /// <summary>
    /// Adds a named text.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="s">The text.</param>
    public void Add(string name, ReadOnlySpan<char> s)
        => AddText(name, s, LogPropertyKind.Text);

    /// <summary>
    /// Adds a named boolean.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public void Add(string name, bool value)
        => AddText(name, value ? bool.TrueString : bool.FalseString, LogPropertyKind.Boolean);

    /// <summary>
    /// Adds a named nullable boolean.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    public void Add(string name, bool? value)
    {
        if (value.HasValue)
        {
            Add(name, value.GetValueOrDefault());
        }
        else
        {
            AddNull(name);
        }
    }

    /// <summary>
    /// Adds a named string.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The value.</param>
    [OverloadResolutionPriority(1)]
    public void Add(string name, string? value)
    {
        if (value is null)
        {
            AddNull(name);
        }
        else
        {
            AddText(name, value, LogPropertyKind.Text);
        }
    }

    /// <summary>
    /// Adds an unnamed text.
    /// </summary>
    /// <param name="text">The text.</param>
    public void Add(string text)
        => AddText(default, text, LogPropertyKind.Text);

    /// <summary>
    /// Adds an unnamed text.
    /// </summary>
    /// <param name="text">The text.</param>
    public void Add(ReadOnlySpan<char> text)
        => AddText(default, text, LogPropertyKind.Text);

    /// <summary>
    /// Adds an unnamed value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    public void Add<T>(T value) where T : unmanaged, ISpanFormattable
        => AddValue(default, value);

    /// <summary>
    /// Adds a named interpolated text.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The interpolated text.</param>
    public void Add(string name, ref DefaultInterpolatedStringHandler value)
    {
        AddText(name, value.Text, LogPropertyKind.Text);
        value.Clear();
    }

    /// <summary>
    /// Adds copies of all the properties of another instance.
    /// </summary>
    /// <param name="properties">The properties to copy.</param>
    public void AddRange(LogProperties properties)
        => AddRange(properties.AsReader());

    /// <summary>
    /// Adds copies of properties, such as those of a <see cref="LogMessage"/>.
    /// </summary>
    /// <param name="properties">The properties to copy.</param>
    public void AddRange(LogPropertiesReader properties)
    {
        var payload = properties.Payload;
        if (payload.IsEmpty)
        {
            return;
        }

        var buffer = _buffer;
        EnsureCapacity(checked(_byteCount + payload.Length), _byteCount);
        if (!ReferenceEquals(buffer, _buffer) && buffer.AsSpan().Overlaps(payload, out var offset))
        {
            payload = _buffer.AsSpan(offset, payload.Length);
        }
        payload.CopyTo(_buffer.AsSpan(_byteCount));
        _byteCount += payload.Length;
        _count += properties.Count;
    }

    /// <summary>
    /// Returns an enumerator for this property set.
    /// </summary>
    /// <returns>The enumerator.</returns>
    public readonly LogPropertiesReader.Enumerator GetEnumerator() => AsReader().GetEnumerator();

    readonly IEnumerator IEnumerable.GetEnumerator()
    {
        var entries = new List<DictionaryEntry>(_count);
        foreach (var property in this)
        {
            entries.Add(new DictionaryEntry(property.Name.ToString(), property.Value.ToString()));
        }

        return entries.GetEnumerator();
    }

    /// <summary>
    /// Removes all properties and gives the buffer back. The instance can be used again.
    /// </summary>
    public void Dispose()
    {
        var buffer = _buffer;
        _buffer = null;
        _byteCount = 0;
        _count = 0;
        if (buffer is not null)
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    internal readonly LogPropertiesReader AsReader() => new(_buffer.AsSpan(0, _byteCount), _count);

    internal void AddNull(ReadOnlySpan<char> name)
        => AddText(name, "null", LogPropertyKind.Null);

    internal void AddText(ReadOnlySpan<char> name, ReadOnlySpan<char> value, LogPropertyKind kind)
    {
        var buffer = _buffer;
        var valueStart = BeginEntry(name, value.Length);
        value = RebaseAfterGrowth(value, buffer);
        value.CopyTo(GetValueSpan(valueStart));
        EndEntry(name.Length, value.Length, kind);
    }

    internal void AddRange(LogRecordProperties properties)
    {
        foreach (var property in properties)
        {
            // UTF-16 never has more characters than UTF-8 has bytes
            var nameStart = checked(_byteCount + LogPropertiesEncoding.HeaderSize);
            EnsureCapacity(checked(nameStart + ((property.Name.Length + property.Value.Length) * sizeof(char))), _byteCount);
            var nameLength = Encoding.UTF8.GetChars(property.Name, GetValueSpan(nameStart));
            var valueLength = Encoding.UTF8.GetChars(property.Value, GetValueSpan(nameStart + (nameLength * sizeof(char))));
            EndEntry(nameLength, valueLength, property.Kind);
        }
    }

    internal void AddValue<T>(ReadOnlySpan<char> name, [DisallowNull] T value) where T : ISpanFormattable?
    {
        // The value is formatted in place
        var kind = LogPropertyKinds.Of(value);
        var buffer = _buffer;
        var valueStart = BeginEntry(name, valueLength: 32);
        name = RebaseAfterGrowth(name, buffer);
        int length;
        try
        {
            while (!LogValueFormatter.TryFormat(value, GetValueSpan(valueStart), out length, LogPropertyKinds.GetFormat(kind)))
            {
                var available = GetValueSpan(valueStart).Length;
                if (available > MaxFormattedValueLength)
                {
                    throw new FormatException("The formatted value is too long.");
                }

                buffer = _buffer;
                EnsureCapacity(_buffer!.Length * 2, valueStart);
                name = RebaseAfterGrowth(name, buffer);
            }

            if ((uint)length > (uint)GetValueSpan(valueStart).Length)
            {
                throw new FormatException("TryFormat returned an invalid length.");
            }
        }
        catch (Exception exception)
        {
            // A failing custom type must not make a log call throw
            AddText(name, $"<format error: {exception.GetType().Name}>", LogPropertyKind.Text);
            return;
        }

        EndEntry(name.Length, length, kind);
    }

    /// <summary>
    /// Writes the name of an entry, which only exists once <see cref="EndEntry"/> is called.
    /// </summary>
    /// <returns>The offset of the value.</returns>
    private int BeginEntry(ReadOnlySpan<char> name, int valueLength)
    {
        var nameStart = _byteCount + LogPropertiesEncoding.HeaderSize;
        var valueStart = checked(nameStart + (name.Length * sizeof(char)));
        var buffer = _buffer;
        EnsureCapacity(checked(valueStart + (valueLength * sizeof(char))), _byteCount);
        name = RebaseAfterGrowth(name, buffer);
        MemoryMarshal.AsBytes(name).CopyTo(_buffer.AsSpan(nameStart));
        return valueStart;
    }

    private readonly ReadOnlySpan<char> RebaseAfterGrowth(ReadOnlySpan<char> value, byte[]? previousBuffer)
    {
        // A caller can append a value read from this list. Growth already copied it; never read the returned array.
        return !ReferenceEquals(previousBuffer, _buffer) && previousBuffer.AsSpan().Overlaps(MemoryMarshal.AsBytes(value), out var offset)
            ? MemoryMarshal.Cast<byte, char>(_buffer.AsSpan(offset, value.Length * sizeof(char)))
            : value;
    }

    private void EndEntry(int nameLength, int valueLength, LogPropertyKind kind)
    {
        LogPropertiesEncoding.WriteHeader(_buffer.AsSpan(_byteCount), nameLength, valueLength, kind);
        _byteCount += LogPropertiesEncoding.HeaderSize + ((nameLength + valueLength) * sizeof(char));
        _count++;
    }

    private readonly Span<char> GetValueSpan(int valueStart) => MemoryMarshal.Cast<byte, char>(_buffer.AsSpan(valueStart));

    private void EnsureCapacity(int requiredLength, int preservedLength)
    {
        var buffer = _buffer;
        if (buffer is not null && buffer.Length >= requiredLength)
        {
            return;
        }

        var newBuffer = ArrayPool<byte>.Shared.Rent(Math.Max(buffer is null ? DefaultBufferSize : buffer.Length * 2, requiredLength));
        _buffer = newBuffer;
        if (buffer is not null)
        {
            buffer.AsSpan(0, preservedLength).CopyTo(newBuffer);
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
}

/// <summary>
/// The layout of properties in memory: for each one a header, the characters of its name, then those of its value.
/// </summary>
internal static class LogPropertiesEncoding
{
    public const int HeaderSize = sizeof(int) * 3;

    public static void WriteHeader(Span<byte> destination, int nameLength, int valueLength, LogPropertyKind kind)
    {
        BinaryPrimitives.WriteInt32LittleEndian(destination, nameLength);
        BinaryPrimitives.WriteInt32LittleEndian(destination[sizeof(int)..], valueLength);
        BinaryPrimitives.WriteInt32LittleEndian(destination[(sizeof(int) * 2)..], (int)kind);
    }

    /// <summary>
    /// Reads an entry of a payload written by <see cref="LogProperties"/>.
    /// </summary>
    public static LogProperty ReadEntry(ReadOnlySpan<byte> payload, scoped ref int position)
    {
        var entry = payload[position..];
        var nameSize = BinaryPrimitives.ReadInt32LittleEndian(entry) * sizeof(char);
        var valueSize = BinaryPrimitives.ReadInt32LittleEndian(entry[sizeof(int)..]) * sizeof(char);
        var kind = (LogPropertyKind)BinaryPrimitives.ReadInt32LittleEndian(entry[(sizeof(int) * 2)..]);
        position += HeaderSize + nameSize + valueSize;
        return new LogProperty(
            MemoryMarshal.Cast<byte, char>(entry.Slice(HeaderSize, nameSize)),
            MemoryMarshal.Cast<byte, char>(entry.Slice(HeaderSize + nameSize, valueSize)),
            kind);
    }
}
