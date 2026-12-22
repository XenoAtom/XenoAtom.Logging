// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// Represents a decoded log message passed to <see cref="LogWriter"/>.
/// </summary>
public readonly ref struct LogMessage
{
    private readonly LogMessageInternal _internalMessage;

    /// <summary>
    /// This constructors cannot be used directly.
    /// </summary>
    [Obsolete("Cannot create an instance of LogMessage directly.", error: true)]
    public LogMessage()
    {
        _internalMessage = null!;
    }

    internal LogMessage(LogMessageInternal message)
    {
        _internalMessage = message;
    }

    internal LogMessageInternal Internal => _internalMessage;

    /// <summary>
    /// Gets the logger that emitted this message.
    /// </summary>
    public Logger Logger => _internalMessage.Logger;

    /// <summary>
    /// Gets the name of the logger that emitted this message.
    /// </summary>
    public ReadOnlySpan<char> LoggerName => _internalMessage.Logger.Name;

    /// <summary>
    /// Gets the level associated with this message.
    /// </summary>
    public LogLevel Level => _internalMessage.Level;

    /// <summary>
    /// Gets the sequence id of this message. It increases with each log call that is enabled, and a message that was dropped
    /// leaves a gap.
    /// </summary>
    public long SequenceId => _internalMessage.SequenceId;

    /// <summary>
    /// Gets the UTC time of this message.
    /// </summary>
    public DateTime Timestamp => _internalMessage.Timestamp.UtcDateTime;

    /// <summary>
    /// Gets the time of this message on a clock that never goes back, or <see langword="null"/> unless
    /// <see cref="LogManagerConfig.IncludeMonotonicTime"/> is set.
    /// </summary>
    /// <remarks>
    /// The origin of the clock is unspecified, usually the start of the system. Use it to order messages and to measure the time
    /// between them, even when the time of the system is adjusted.
    /// </remarks>
    public TimeSpan? MonotonicTime => _internalMessage.MonotonicTime;

    /// <summary>
    /// Gets the event id associated with this message.
    /// </summary>
    public LogEventId EventId => _internalMessage.EventId;

    /// <summary>
    /// Gets the identifier of the thread that emitted this message.
    /// </summary>
    public int ThreadId => _internalMessage.ThreadId;

    /// <summary>
    /// Gets the name of the thread that emitted this message, empty if it has none.
    /// </summary>
    public ReadOnlySpan<char> ThreadName => _internalMessage.ThreadName;

    /// <summary>
    /// Gets the active scope when this message was emitted.
    /// </summary>
    public LogScope Scope => new(_internalMessage.Scope);

    /// <summary>
    /// Gets the textual message payload.
    /// </summary>
    public ReadOnlySpan<char> Text => _internalMessage.Text;

    /// <summary>
    /// Gets the template of this message, such as <c>User {userId} connected</c>, for a message of a method with
    /// <see cref="LogMethodAttribute"/>; otherwise <see langword="null"/>.
    /// </summary>
    /// <remarks>All the messages of the same method have the same template, which helps to group them.</remarks>
    public string? MessageTemplate => _internalMessage.MessageTemplate;

    /// <summary>
    /// Gets the additional structured properties.
    /// </summary>
    public LogPropertiesReader Properties => _internalMessage.Properties;

    /// <summary>
    /// Gets the attachment associated with this message.
    /// </summary>
    public object? Attachment => _internalMessage.Attachment;

    /// <summary>
    /// Gets the exception attached to this message.
    /// </summary>
    /// <remarks>
    /// This property is a convenience view over <see cref="Attachment"/>.
    /// </remarks>
    public Exception? Exception => _internalMessage.Attachment as Exception;

    /// <summary>
    /// Gets the full text of the exception, or <see langword="null"/>. It is computed once for all writers.
    /// </summary>
    /// <remarks>A message that comes from a <see cref="LogRecord"/> has this text but no <see cref="Exception"/>.</remarks>
    public string? ExceptionText => _internalMessage.ExceptionText;

    /// <summary>
    /// Gets a value indicating whether <see cref="Text"/> contains markup tags.
    /// </summary>
    public bool IsMarkup => _internalMessage.IsMarkup;

    /// <summary>
    /// Gets a value indicating whether this message was dispatched from a record with missing content.
    /// </summary>
    public bool IsTruncated => _internalMessage.IsTruncated;

    internal bool IsFromRecord => _internalMessage.IsFromRecord;

    /// <summary>
    /// Gets the format provider for format-sensitive rendering.
    /// </summary>
    public IFormatProvider FormatProvider => _internalMessage.FormatProvider;
}
