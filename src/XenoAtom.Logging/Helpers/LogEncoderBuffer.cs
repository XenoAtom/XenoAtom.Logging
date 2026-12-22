// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Text;

namespace XenoAtom.Logging.Helpers;

/// <summary>
/// Provides a pooled byte buffer used to encode text for output writers.
/// </summary>
public ref struct LogEncoderBuffer
{
    private const int MaxLengthWithoutCount = 16 * 1024;

    private byte[]? _byteBuffer;

    /// <summary>
    /// Encodes UTF-16 text into bytes using the specified <paramref name="encoding"/>.
    /// </summary>
    /// <param name="text">The text to encode.</param>
    /// <param name="encoding">The target encoding.</param>
    /// <returns>A span over the encoded bytes.</returns>
    public ReadOnlySpan<byte> Encode(ReadOnlySpan<char> text, Encoding encoding) => Encode(text, default, encoding);

    /// <summary>
    /// Encodes a text and its end of line into consecutive bytes using the specified <paramref name="encoding"/>.
    /// </summary>
    /// <param name="text">The text to encode.</param>
    /// <param name="newLine">The end of line to encode after the text.</param>
    /// <param name="encoding">The target encoding.</param>
    /// <returns>A span over the encoded bytes, valid until the next call or the disposal of this instance.</returns>
    public ReadOnlySpan<byte> Encode(ReadOnlySpan<char> text, ReadOnlySpan<char> newLine, Encoding encoding)
    {
        // Counting bytes reads the whole text, so it is only done for long ones
        var capacity = text.Length <= MaxLengthWithoutCount
            ? encoding.GetMaxByteCount(text.Length) + encoding.GetMaxByteCount(newLine.Length)
            : checked(encoding.GetByteCount(text) + encoding.GetByteCount(newLine));
        if (_byteBuffer is { } previousBuffer && previousBuffer.Length < capacity)
        {
            _byteBuffer = null;
            ArrayPool<byte>.Shared.Return(previousBuffer);
        }

        var byteBuffer = _byteBuffer ??= ArrayPool<byte>.Shared.Rent(capacity);
        var byteCount = encoding.GetBytes(text, byteBuffer);
        byteCount += encoding.GetBytes(newLine, byteBuffer.AsSpan(byteCount));
        return new ReadOnlySpan<byte>(byteBuffer, 0, byteCount);
    }

    /// <summary>
    /// Returns any rented buffers to the shared pool.
    /// </summary>
    public void Dispose()
    {
        var byteBuffer = _byteBuffer;
        if (byteBuffer != null)
        {
            ArrayPool<byte>.Shared.Return(byteBuffer);
            _byteBuffer = null;
        }
    }
}
