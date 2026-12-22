// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace XenoAtom.Logging;

internal sealed class LogMessageInternal
{
    private const int DefaultTextCapacity = 256;
    private const int DefaultMaxRetainedTextCapacity = 4096;
    private const int MaxFormattedValueLength = 1024 * 1024;

    private char[]? _textBuffer;
    private int _textLength;

    /// <summary>
    /// The writers that receive this message, while it is queued.
    /// </summary>
    internal LogWriter[] Writers = [];

    /// <summary>
    /// Zero, or the number of writers that led to this message: one when a writer logs a message, and so on.
    /// </summary>
    internal int NestingDepth;

    /// <summary>
    /// The state of the thread that logs this message, only valid until the message is submitted.
    /// </summary>
    internal LogThreadState LoggingThread = null!;

    public Logger Logger { get; private set; } = null!;
    public LogLevel Level { get; private set; }
    public DateTimeOffset Timestamp { get; private set; }
    public LogEventId EventId { get; private set; } = LogEventId.Empty;
    public Thread Thread { get; private set; } = null!;
    public object? Attachment { get; private set; }
    public bool IsMarkup { get; private set; }
    public LogScopeSnapshot Scope { get; private set; } = LogScopeSnapshot.Empty;
    public LogPropertiesSnapshot Properties { get; private set; } = LogPropertiesSnapshot.Empty;
    public long SequenceId { get; private set; }

    public IFormatProvider FormatProvider { get; private set; } = CultureInfo.InvariantCulture;

    public ReadOnlySpan<char> Text
        => _textBuffer is null ? ReadOnlySpan<char>.Empty : _textBuffer.AsSpan(0, _textLength);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Initialize(
        LogThreadState thread,
        Logger logger,
        LogLevel level,
        TimeProvider timeProvider,
        long sequenceId,
        LogScopeSnapshot scope,
        LogEventId eventId,
        LogPropertiesSnapshot properties,
        object? attachment,
        bool isMarkup,
        IFormatProvider formatProvider,
        int initialTextCapacity)
    {
        LoggingThread = thread;
        NestingDepth = thread.Depth;
        Logger = logger;
        Level = level;
        Timestamp = timeProvider.GetUtcNow();
        SequenceId = sequenceId;
        Thread = thread.Thread;
        Scope = scope;
        EventId = eventId;
        Properties = properties;
        Attachment = attachment;
        IsMarkup = isMarkup;
        FormatProvider = formatProvider;
        _textLength = 0;
        EnsureTextCapacity(initialTextCapacity);
    }

    /// <summary>
    /// Makes this message tell that messages were dropped.
    /// </summary>
    public void InitializeDropNotice(long droppedCount, TimeProvider timeProvider)
    {
        using var properties = new LogProperties { ("DroppedMessages", droppedCount) };
        Initialize(
            LogThreadState.Current,
            LogManager.InternalLogger,
            LogLevel.Warn,
            timeProvider,
            LogManager.NextSequenceId(),
            LogScopeSnapshot.Empty,
            LogManager.MessagesDroppedEventId,
            properties.Snapshot(),
            attachment: null,
            isMarkup: false,
            CultureInfo.InvariantCulture,
            initialTextCapacity: 0);
        AppendFormatted(droppedCount);
        AppendLiteral(" log messages were dropped because the logging queue was full");
    }

    public void Reset()
    {
        Scope.Dispose();
        Scope = LogScopeSnapshot.Empty;

        Properties.Dispose();
        Properties = LogPropertiesSnapshot.Empty;

        Logger = null!;
        Level = default;
        Timestamp = default;
        EventId = LogEventId.Empty;
        Thread = null!;
        LoggingThread = null!;
        Attachment = null;
        IsMarkup = false;
        FormatProvider = CultureInfo.InvariantCulture;
        Writers = [];
        NestingDepth = 0;
        SequenceId = 0;
        _textLength = 0;
    }

    public void TrimRetainedTextBuffer(int? maxRetainedLength = null)
    {
        var buffer = _textBuffer;
        if (buffer is null)
        {
            return;
        }

        var limit = maxRetainedLength ?? DefaultMaxRetainedTextCapacity;
        if (limit <= 0)
        {
            ArrayPool<char>.Shared.Return(buffer);
            _textBuffer = null;
            _textLength = 0;
            return;
        }

        if (buffer.Length <= limit)
        {
            return;
        }

        ArrayPool<char>.Shared.Return(buffer);
        _textBuffer = null;
        _textLength = 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendLiteral(ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
        {
            return;
        }

        EnsureTextCapacity(_textLength + value.Length);
        value.CopyTo(_textBuffer!.AsSpan(_textLength));
        _textLength += value.Length;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendLiteral(string value)
        => AppendLiteral(value.AsSpan());

    public void AppendLiteral(ReadOnlySpan<byte> utf8Value)
    {
        if (utf8Value.IsEmpty)
        {
            return;
        }

        var charCount = Encoding.UTF8.GetCharCount(utf8Value);
        EnsureTextCapacity(_textLength + charCount);
        _textLength += Encoding.UTF8.GetChars(utf8Value, _textBuffer!.AsSpan(_textLength));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(ReadOnlySpan<char> value, int alignment)
        => AppendAligned(value, alignment);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(string value, int alignment)
        => AppendAligned(value.AsSpan(), alignment);

    [SkipLocalsInit]
    public void AppendFormatted(ReadOnlySpan<byte> utf8Value, int alignment)
    {
        if (utf8Value.IsEmpty)
        {
            return;
        }

        var charCount = Encoding.UTF8.GetCharCount(utf8Value);
        if (charCount <= 256)
        {
            Span<char> stackBuffer = stackalloc char[256];
            var written = Encoding.UTF8.GetChars(utf8Value, stackBuffer);
            AppendAligned(stackBuffer[..written], alignment);
            return;
        }

        var rented = ArrayPool<char>.Shared.Rent(charCount);
        try
        {
            var written = Encoding.UTF8.GetChars(utf8Value, rented);
            AppendAligned(rented.AsSpan(0, written), alignment);
        }
        finally
        {
            ArrayPool<char>.Shared.Return(rented);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(bool value)
        => AppendLiteral(value ? bool.TrueString : bool.FalseString);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(bool value, int alignment)
        => AppendAligned((value ? bool.TrueString : bool.FalseString).AsSpan(), alignment);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T value) where T : unmanaged, ISpanFormattable
        => AppendFormatted(value, alignment: 0, format: null);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T value, int alignment) where T : unmanaged, ISpanFormattable
        => AppendFormatted(value, alignment, format: null);

    public void AppendFormatted<T>(T value, int alignment, string? format) where T : unmanaged, ISpanFormattable
    {
        // The value is formatted in place, then moved when it needs padding on its left
        var start = _textLength;
        try
        {
            int charsWritten;
            while (!value.TryFormat(_textBuffer.AsSpan(start), out charsWritten, format, FormatProvider))
            {
                GrowForFormattedValue();
            }

            if ((uint)charsWritten > (uint)(_textBuffer!.Length - start))
            {
                throw new FormatException("TryFormat returned an invalid length.");
            }

            _textLength = start + charsWritten;
        }
        catch (Exception exception)
        {
            // An invalid format or a failing custom type must not make a log call throw
            _textLength = start;
            AppendLiteral("<format error: ");
            AppendLiteral(exception.GetType().Name);
            AppendLiteral(">");
        }

        var padding = Math.Abs((long)alignment) - (_textLength - start);
        if (padding > 0)
        {
            var length = _textLength - start;
            AppendSpaces((int)padding);
            if (alignment > 0)
            {
                _textBuffer.AsSpan(start, length).CopyTo(_textBuffer.AsSpan(start + (int)padding));
                _textBuffer.AsSpan(start, (int)padding).Fill(' ');
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T? value) where T : unmanaged, ISpanFormattable
    {
        if (value.HasValue)
        {
            AppendFormatted(value.Value);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T? value, int alignment) where T : unmanaged, ISpanFormattable
    {
        if (value.HasValue)
        {
            AppendFormatted(value.Value, alignment);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T? value, int alignment, string? format) where T : unmanaged, ISpanFormattable
    {
        if (value.HasValue)
        {
            AppendFormatted(value.Value, alignment, format);
        }
    }

    private void GrowForFormattedValue()
    {
        var available = _textBuffer!.Length - _textLength;
        if (available > MaxFormattedValueLength)
        {
            throw new FormatException("The formatted value is too long.");
        }

        EnsureTextCapacity(_textLength + Math.Max(DefaultTextCapacity, available * 2));
    }

    private void EnsureTextCapacity(int requiredLength)
    {
        if (requiredLength <= 0)
        {
            requiredLength = DefaultTextCapacity;
        }

        var buffer = _textBuffer;
        if (buffer is null)
        {
            _textBuffer = ArrayPool<char>.Shared.Rent(Math.Max(DefaultTextCapacity, requiredLength));
            return;
        }

        if (buffer.Length >= requiredLength)
        {
            return;
        }

        var newBuffer = ArrayPool<char>.Shared.Rent(Math.Max(buffer.Length * 2, requiredLength));
        buffer.AsSpan(0, _textLength).CopyTo(newBuffer);
        ArrayPool<char>.Shared.Return(buffer);
        _textBuffer = newBuffer;
    }

    private void AppendAligned(ReadOnlySpan<char> value, int alignment)
    {
        if (alignment == 0)
        {
            AppendLiteral(value);
            return;
        }

        var width = Math.Abs(alignment);
        var padding = width - value.Length;
        if (padding <= 0)
        {
            AppendLiteral(value);
            return;
        }

        EnsureTextCapacity(_textLength + width);
        if (alignment > 0)
        {
            AppendSpaces(padding);
            AppendLiteral(value);
        }
        else
        {
            AppendLiteral(value);
            AppendSpaces(padding);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AppendSpaces(int count)
    {
        if (count <= 0)
        {
            return;
        }

        EnsureTextCapacity(_textLength + count);
        _textBuffer!.AsSpan(_textLength, count).Fill(' ');
        _textLength += count;
    }
}
