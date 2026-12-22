// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

/// <summary>
/// Represents a logger bound to a category name.
/// </summary>
/// <remarks>
/// Instances are safe for concurrent log calls. Before the initialization of <see cref="LogManager"/> and after its shutdown,
/// all levels are disabled and log calls do nothing.
/// </remarks>
public sealed partial class Logger
{
    // Above all levels, so that nothing is logged
    private const int DisabledLevel = int.MaxValue;

    private int _level;
    private ComputedLoggerState? _state;

    internal Logger(string name)
    {
        Name = name;
        _level = DisabledLevel;
    }

    /// <summary>
    /// Gets the logger category name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Determines whether this logger is enabled for the specified <paramref name="level"/>.
    /// </summary>
    /// <param name="level">The log level to evaluate.</param>
    /// <returns>
    /// <see langword="true"/> when a writer can receive messages at this level; <see langword="false"/> otherwise, and for
    /// <see cref="LogLevel.All"/> and <see cref="LogLevel.None"/>, which are not levels of messages.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsEnabled(LogLevel level) => (int)level >= Volatile.Read(ref _level) && level is > LogLevel.All and < LogLevel.None;

    internal ComputedLoggerState? State => Volatile.Read(ref _state);

    /// <summary>
    /// Begins a logging scope that appends <paramref name="properties"/> to subsequent log messages.
    /// </summary>
    /// <param name="properties">The scope properties, which are copied.</param>
    /// <returns>A scope token that must be disposed to close the scope.</returns>
    public LogBeginScope BeginScope(LogProperties properties)
    {
        return new LogBeginScope(LogScopeContext.Push(properties.AsReader()));
    }

    /// <summary>
    /// Gives a record, usually received from another process, to the writers of this logger.
    /// </summary>
    /// <inheritdoc cref="Dispatch(LogRecord, LogProperties)"/>
    public bool Dispatch(LogRecord record) => Dispatch(record, default);

    /// <summary>
    /// Gives a record, usually received from another process, to the writers of this logger.
    /// </summary>
    /// <param name="record">The record, which is copied.</param>
    /// <param name="properties">
    /// More properties, such as the identity of the sender. They come before those of the record, so that
    /// <see cref="LogPropertiesReader.TryGetProperty"/> finds them even if the record has a property with the same name.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the message was submitted for processing, not a guarantee of delivery to a writer;
    /// <see langword="false"/> if its level is disabled, it was rejected before submission, or logging is not initialized.
    /// </returns>
    /// <remarks>
    /// The level, the writers and the filters are those of this logger, and the message has its name: the name in the record is
    /// ignored, as its sender could have written any. The sequence id, the times and the thread are those of the record.
    /// </remarks>
    /// <exception cref="ArgumentException"><paramref name="record"/> was not read by <see cref="LogRecord.Read(ReadOnlySpan{byte}, out LogRecord, out int)"/>.</exception>
    public bool Dispatch(LogRecord record, LogProperties properties)
    {
        record.ThrowIfDefault();
        if (!IsEnabled(record.Level) || State is not { } state)
        {
            return false;
        }

        var thread = LogThreadState.Current;
        if (!state.Processor.TryRent(thread, record.Level, state.OverflowMode, out var message))
        {
            return false;
        }

        try
        {
            message.RentalProcessor = state.Processor;
            message.Initialize(thread, this, record, in properties);
        }
        catch
        {
            state.Processor.ReturnUnsubmitted(thread, message);
            throw;
        }

        // Submit transfers ownership, including when a writer is configured to throw.
        return Submit(message);
    }

    internal void Configure(ComputedLoggerState state)
    {
        Volatile.Write(ref _state, state);
        // A level without any writer is disabled, which also saves formatting its messages
        var level = Math.Max((int)state.Level, (int)LogLevel.Trace);
        while (level < (int)LogLevel.None && state.WritersPerLevel[level].Length == 0)
        {
            level++;
        }

        Volatile.Write(ref _level, level >= (int)LogLevel.None ? DisabledLevel : level);
    }

    internal void Disable()
    {
        Volatile.Write(ref _level, DisabledLevel);
        Volatile.Write(ref _state, null);
    }

    /// <summary>
    /// Logs a text.
    /// </summary>
    internal void LogText(LogLevel level, LogEventId eventId, object? attachment, in LogProperties properties, ReadOnlySpan<char> text, bool isMarkup)
    {
        if (IsEnabled(level) && TryCreateMessage(level, eventId, attachment, in properties, messageTemplate: null, isMarkup, text.Length) is { } message)
        {
            message.AppendText(text);
            Submit(message);
        }
    }

    /// <summary>
    /// Creates a message for the current configuration, to give to <see cref="Submit"/> once its text is complete.
    /// </summary>
    /// <returns>The message, or <see langword="null"/> if it is dropped or if logging was just shut down.</returns>
    internal LogMessageInternal? TryCreateMessage(
        LogLevel level,
        LogEventId eventId,
        object? attachment,
        in LogProperties properties,
        string? messageTemplate,
        bool isMarkup,
        int textCapacity)
    {
        if (State is not { } state)
        {
            return null;
        }

        // A dropped message also takes a sequence id, which makes it visible as a gap
        var processor = state.Processor;
        var sequenceId = processor.NextSequenceId();
        var thread = LogThreadState.Current;
        if (!processor.TryRent(thread, level, state.OverflowMode, out var message))
        {
            return null;
        }

        message.Initialize(thread, this, level, processor, sequenceId, eventId, attachment, in properties, messageTemplate, isMarkup, textCapacity);
        return message;
    }

    /// <summary>
    /// Gives a message to the current configuration, which owns it from now on.
    /// </summary>
    /// <returns><see langword="false"/> if logging was shut down.</returns>
    internal bool Submit(LogMessageInternal message)
    {
        var thread = message.LoggingThread;
        while (State is { } state)
        {
            if (state.Generation.TryEnter(thread, out var isNested))
            {
                try
                {
                    state.Processor.Log(message, state.WritersPerLevel[(int)message.Level], state.OverflowMode);
                }
                finally
                {
                    state.Generation.Exit(thread, isNested);
                }

                return true;
            }

            // The generation was closed after its replacement was published: read the state again
        }

        // Logging was shut down while the message was being built
        message.ReturnUnsubmitted();
        return false;
    }
}
