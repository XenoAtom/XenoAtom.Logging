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
    internal void Submit(LogMessageInternal message)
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

                return;
            }

            // The generation was closed after its replacement was published: read the state again
        }

        // Logging was shut down while the message was being built
        thread.ReturnMessage(message);
    }
}
