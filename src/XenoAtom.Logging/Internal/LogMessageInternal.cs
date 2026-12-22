// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace XenoAtom.Logging;

/// <summary>
/// The content of a message. It is reused, with its buffers, to log without allocating.
/// </summary>
internal sealed class LogMessageInternal
{
    private const int DefaultTextCapacity = 256;
    private const int DefaultMaxRetainedTextCapacity = 4096;
    private const int MaxFormattedValueLength = 1024 * 1024;

    private char[]? _textBuffer;
    private int _textLength;
    private LogProperties _properties;
    private Thread? _thread; // Null for a record
    private int _recordThreadId;
    private string? _recordThreadName;
    private string? _exceptionText;

    /// <summary>
    /// The writers that receive this message, while it is queued.
    /// </summary>
    internal LogWriter[] Writers = [];

    /// <summary>
    /// Zero, or the number of writers that led to this message: one when a writer logs a message, and so on.
    /// </summary>
    internal int NestingDepth;

    /// <summary>
    /// Whether this message originated in the error handler, including when dispatched on another thread.
    /// </summary>
    internal bool IsFromErrorHandler;

    /// <summary>
    /// The state of the thread that logs this message, only valid until the message is submitted.
    /// </summary>
    internal LogThreadState LoggingThread = null!;

    /// <summary>
    /// Indicates that the values of an interpolated text are also added as properties.
    /// </summary>
    internal bool CapturesValues;

    public Logger Logger { get; private set; } = null!;

    public LogLevel Level { get; private set; }

    public DateTimeOffset Timestamp { get; private set; }

    public TimeSpan? MonotonicTime { get; private set; }

    public LogEventId EventId { get; private set; }

    public object? Attachment { get; private set; }

    public string? MessageTemplate { get; private set; }

    public bool IsMarkup { get; private set; }

    public bool IsTruncated { get; private set; }

    public bool IsFromRecord { get; private set; }

    public LogScopeNode? Scope { get; private set; }

    public long SequenceId { get; private set; }

    public IFormatProvider FormatProvider => CultureInfo.InvariantCulture;

    public int ThreadId => _thread?.ManagedThreadId ?? _recordThreadId;

    public ReadOnlySpan<char> ThreadName => _thread is { } thread ? thread.Name : _recordThreadName;

    public ReadOnlySpan<char> Text => _textBuffer.AsSpan(0, _textLength);

    public LogPropertiesReader Properties => _properties.AsReader();

    /// <summary>
    /// Gets the properties to change them.
    /// </summary>
    public ref LogProperties PropertyList => ref _properties;

    public string? ExceptionText
    {
        get
        {
            // Several writers can read it at once only if they receive the same text
            if (_exceptionText is null && Attachment is Exception exception)
            {
                try
                {
                    _exceptionText = exception.ToString();
                }
                catch (Exception toStringException)
                {
                    _exceptionText = $"{exception.GetType()} <ToString error: {toStringException.GetType().Name}>";
                }
            }

            return _exceptionText;
        }
    }

    public void Initialize(
        LogThreadState thread,
        Logger logger,
        LogLevel level,
        LogMessageProcessor processor,
        long sequenceId,
        LogEventId eventId,
        object? attachment,
        in LogProperties properties,
        string? messageTemplate,
        bool isMarkup,
        int textCapacity)
    {
        LoggingThread = thread;
        NestingDepth = thread.Depth;
        IsFromErrorHandler = thread.IsInErrorHandler;
        _thread = thread.Thread;
        Logger = logger;
        Level = level;
        Timestamp = processor.GetUtcNow();
        MonotonicTime = processor.IncludesMonotonicTime ? processor.GetMonotonicTime() : null;
        CapturesValues = processor.CapturesValues;
        SequenceId = sequenceId;
        Scope = LogScopeContext.Current;
        EventId = eventId;
        Attachment = attachment;
        MessageTemplate = messageTemplate;
        IsMarkup = isMarkup;
        if (properties.Count > 0)
        {
            _properties.AddRange(properties);
        }

        EnsureTextCapacity(Math.Max(DefaultTextCapacity, textCapacity));
    }

    /// <summary>
    /// Makes this message the one of a record, with more properties before those of the record.
    /// </summary>
    public void Initialize(LogThreadState thread, Logger logger, LogRecord record, in LogProperties properties)
    {
        LoggingThread = thread;
        NestingDepth = thread.Depth;
        IsFromErrorHandler = thread.IsInErrorHandler;
        Logger = logger;
        Level = record.Level;
        Timestamp = record.Timestamp;
        MonotonicTime = record.MonotonicTime;
        SequenceId = record.SequenceId;
        Scope = LogScopeNode.Create(record.Scopes);
        EventId = new LogEventId(record.EventId, record.HasEventName ? LogStringCache.GetString(record.EventName) ?? string.Empty : null);
        MessageTemplate = record.HasMessageTemplate ? LogStringCache.GetString(record.MessageTemplate) ?? string.Empty : null;
        IsMarkup = record.IsMarkup;
        IsTruncated = record.IsTruncated;
        IsFromRecord = true;
        _recordThreadId = record.ThreadId;
        _recordThreadName = LogStringCache.GetString(record.ThreadName);
        _exceptionText = record.HasExceptionText ? Encoding.UTF8.GetString(record.ExceptionText) : null;
        _properties.AddRange(properties);
        _properties.AddRange(record.Properties);
        EnsureTextCapacity(DefaultTextCapacity);
        AppendText(record.Text, alignment: 0);
    }

    /// <summary>
    /// Makes this message a copy of another one, for a queue that outlives it.
    /// </summary>
    public void Initialize(LogMessageInternal source)
    {
        NestingDepth = source.NestingDepth;
        IsFromErrorHandler = source.IsFromErrorHandler;
        Logger = source.Logger;
        Level = source.Level;
        Timestamp = source.Timestamp;
        MonotonicTime = source.MonotonicTime;
        SequenceId = source.SequenceId;
        Scope = source.Scope;
        EventId = source.EventId;
        Attachment = source.Attachment;
        MessageTemplate = source.MessageTemplate;
        IsMarkup = source.IsMarkup;
        IsTruncated = source.IsTruncated;
        IsFromRecord = source.IsFromRecord;
        _thread = source._thread;
        _recordThreadId = source._recordThreadId;
        _recordThreadName = source._recordThreadName;
        _exceptionText = source._exceptionText;
        _properties.AddRange(source._properties);
        EnsureTextCapacity(Math.Max(DefaultTextCapacity, source._textLength));
        AppendText(source.Text);
    }

    /// <summary>
    /// Clears the content and keeps the buffers.
    /// </summary>
    public void Reset()
    {
        Writers = [];
        NestingDepth = 0;
        IsFromErrorHandler = false;
        LoggingThread = null!;
        CapturesValues = false;
        Logger = null!;
        Level = default;
        Timestamp = default;
        MonotonicTime = null;
        EventId = default;
        Attachment = null;
        MessageTemplate = null;
        IsMarkup = false;
        IsTruncated = false;
        IsFromRecord = false;
        Scope = null;
        SequenceId = 0;
        _thread = null;
        _recordThreadId = 0;
        _recordThreadName = null;
        _exceptionText = null;
        _textLength = 0;
        _properties.Reset();
    }

    /// <summary>
    /// Releases the buffers that are longer than a number of characters. The message must be reset before.
    /// </summary>
    public void TrimRetainedBuffers(int maxRetainedLength = DefaultMaxRetainedTextCapacity)
    {
        if (_textBuffer is { } buffer && buffer.Length > maxRetainedLength)
        {
            _textBuffer = null;
            ArrayPool<char>.Shared.Return(buffer);
        }

        if (_properties.BufferLength > maxRetainedLength * sizeof(char))
        {
            _properties.Dispose();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendText(ReadOnlySpan<char> value)
    {
        if (value.Length > _textBuffer!.Length - _textLength)
        {
            EnsureTextCapacity(checked(_textLength + value.Length));
        }

        value.CopyTo(_textBuffer.AsSpan(_textLength));
        _textLength += value.Length;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendText(ReadOnlySpan<char> value, int alignment)
    {
        var start = _textLength;
        AppendText(value);
        if (alignment != 0)
        {
            AlignText(start, alignment);
        }
    }

    /// <summary>
    /// Appends a UTF-8 text.
    /// </summary>
    /// <returns>The offset of the appended text.</returns>
    public int AppendText(ReadOnlySpan<byte> utf8Value, int alignment)
    {
        var start = _textLength;
        EnsureTextCapacity(checked(start + Encoding.UTF8.GetCharCount(utf8Value)));
        _textLength += Encoding.UTF8.GetChars(utf8Value, _textBuffer.AsSpan(start));
        if (alignment != 0)
        {
            AlignText(start, alignment);
        }

        return start;
    }

    /// <summary>
    /// Appends a value, and adds it as a property if a name is given.
    /// </summary>
    public void AppendValue<T>(T value, int alignment, string? format, string? propertyName) where T : ISpanFormattable?
    {
        if (value is null)
        {
            AlignText(_textLength, alignment);
            if (!string.IsNullOrEmpty(propertyName))
            {
                _properties.AddNull(propertyName);
            }

            return;
        }

        var start = _textLength;
        var isFormatted = FormatValue(value, format);
        if (!string.IsNullOrEmpty(propertyName))
        {
            var kind = LogPropertyKinds.Of<T>();
            if (isFormatted && string.IsNullOrEmpty(format) && LogPropertyKinds.GetFormat(kind) is null)
            {
                // The property has the same text
                _properties.AddText(propertyName, _textBuffer.AsSpan(start, _textLength - start), kind);
            }
            else
            {
                _properties.AddValue(propertyName, value);
            }
        }

        if (alignment != 0)
        {
            AlignText(start, alignment);
        }
    }

    public void AppendValue<T>(T? value, int alignment, string? format, string? propertyName) where T : unmanaged, ISpanFormattable
    {
        if (value.HasValue)
        {
            AppendValue(value.GetValueOrDefault(), alignment, format, propertyName);
        }
        else
        {
            AppendValue((ISpanFormattable?)null, alignment, format, propertyName);
        }
    }

    public void CaptureProperty(string? name, string? value)
    {
        if (!string.IsNullOrEmpty(name))
        {
            _properties.Add(name, value);
        }
    }

    public void CaptureProperty(string? name, ReadOnlySpan<char> value)
    {
        if (!string.IsNullOrEmpty(name))
        {
            _properties.Add(name, value);
        }
    }

    private bool FormatValue<T>([DisallowNull] T value, string? format) where T : ISpanFormattable?
    {
        // The value is formatted in place
        var start = _textLength;
        try
        {
            int charsWritten;
            while (!LogValueFormatter.TryFormat(value, _textBuffer.AsSpan(start), out charsWritten, format))
            {
                var available = _textBuffer!.Length - start;
                if (available > MaxFormattedValueLength)
                {
                    throw new FormatException("The formatted value is too long.");
                }

                EnsureTextCapacity(start + Math.Max(DefaultTextCapacity, available * 2));
            }

            if ((uint)charsWritten > (uint)(_textBuffer!.Length - start))
            {
                throw new FormatException("TryFormat returned an invalid length.");
            }

            _textLength = start + charsWritten;
            return true;
        }
        catch (Exception exception)
        {
            // An invalid format or a failing custom type must not make a log call throw
            _textLength = start;
            AppendText("<format error: ");
            AppendText(exception.GetType().Name);
            AppendText(">");
            return false;
        }
    }

    /// <summary>
    /// Adds spaces before or after the end of the text.
    /// </summary>
    private void AlignText(int start, int alignment)
    {
        var length = _textLength - start;
        var width = Math.Min(Math.Abs((long)alignment), MaxFormattedValueLength);
        if (width <= length)
        {
            return;
        }

        var padding = (int)width - length;
        EnsureTextCapacity(checked(_textLength + padding));
        var text = _textBuffer.AsSpan(start, (int)width);
        if (alignment > 0)
        {
            text[..length].CopyTo(text[padding..]);
            text[..padding].Fill(' ');
        }
        else
        {
            text[length..].Fill(' ');
        }

        _textLength += padding;
    }

    private void EnsureTextCapacity(int requiredLength)
    {
        var buffer = _textBuffer;
        if (buffer is not null && buffer.Length >= requiredLength)
        {
            return;
        }

        var newBuffer = ArrayPool<char>.Shared.Rent(buffer is null ? requiredLength : Math.Max(buffer.Length * 2, requiredLength));
        _textBuffer = newBuffer;
        if (buffer is not null)
        {
            buffer.AsSpan(0, _textLength).CopyTo(newBuffer);
            ArrayPool<char>.Shared.Return(buffer);
        }
    }
}
