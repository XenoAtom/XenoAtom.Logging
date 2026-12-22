// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Runtime.InteropServices;

namespace XenoAtom.Logging.Helpers;

/// <summary>
/// Provides a pooled character buffer used by <see cref="LogFormatter"/> implementations.
/// </summary>
public ref struct LogFormatterBuffer
{
    private const int MaxBufferSize = 1 << 30;

    private byte[]? _charBuffer;

    internal const int DefaultFormatterBufferSize = 16384;

    /// <summary>
    /// Formats a message into the pooled buffer using the provided formatter.
    /// </summary>
    /// <param name="logMessage">The message to format.</param>
    /// <param name="formatter">The formatter used to render text.</param>
    /// <param name="segments">Associated formatting segments.</param>
    /// <returns>A span over the formatted characters, valid until the next call or the disposal of this instance.</returns>
    /// <exception cref="InvalidOperationException">The formatter needs more than 512 million characters.</exception>
    public ReadOnlySpan<char> Format(LogMessage logMessage, LogFormatter formatter, ref LogMessageFormatSegments segments)
    {
        while (true)
        {
            var buffer = _charBuffer ??= ArrayPool<byte>.Shared.Rent(DefaultFormatterBufferSize);
            var chars = MemoryMarshal.Cast<byte, char>(buffer.AsSpan());
            segments.Reset();
            if (formatter.TryFormat(logMessage, chars, out var charsWritten, ref segments))
            {
                return chars[..charsWritten];
            }

            if (buffer.Length >= MaxBufferSize)
            {
                throw new InvalidOperationException($"{formatter.GetType()} did not format a message into {chars.Length} characters.");
            }

            _charBuffer = null;
            ArrayPool<byte>.Shared.Return(buffer);
            _charBuffer = ArrayPool<byte>.Shared.Rent(buffer.Length * 2);
        }
    }

    /// <summary>
    /// Returns any rented buffers to the shared pool.
    /// </summary>
    public void Dispose()
    {
        if (_charBuffer != null)
        {
            ArrayPool<byte>.Shared.Return(_charBuffer);
            _charBuffer = null;
        }
    }
}
