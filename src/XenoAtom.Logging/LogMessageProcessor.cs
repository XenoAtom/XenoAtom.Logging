// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace XenoAtom.Logging;

/// <summary>
/// Base type for components that process log messages.
/// </summary>
internal abstract class LogMessageProcessor
{
    private PaddedLong _sequenceId;
    private volatile LogConfigurationGeneration _generation;
    private readonly TimeProvider? _customTimeProvider;

    private protected LogMessageProcessor(LogManagerConfig config)
    {
        _customTimeProvider = config.TimeProvider == TimeProvider.System ? null : config.TimeProvider;
        IncludesMonotonicTime = config.IncludeMonotonicTime;
        CapturesValues = config.CaptureInterpolatedValues;
        FlushLevel = config.FlushLevel;
        ShutdownTimeout = config.ShutdownTimeout;
        Errors = new LogErrorReporter(() => config.ErrorHandler);
        _generation = new LogConfigurationGeneration(this, []);
    }

    public bool IncludesMonotonicTime { get; }

    public bool CapturesValues { get; }

    /// <summary>
    /// Gets the level from which writers are flushed right after a message.
    /// </summary>
    public LogLevel FlushLevel { get; }

    public TimeSpan ShutdownTimeout { get; }

    public LogErrorReporter Errors { get; }

    /// <summary>
    /// Gets the number of messages that did not reach the writers.
    /// </summary>
    public abstract long DroppedCount { get; }

    /// <summary>
    /// Gets the time of a message.
    /// </summary>
    public void ReadClock(out DateTimeOffset timestamp, out TimeSpan? monotonicTime)
    {
        if (_customTimeProvider is null)
        {
            timestamp = DateTimeOffset.UtcNow;
            monotonicTime = IncludesMonotonicTime ? Stopwatch.GetElapsedTime(0) : null;
        }
        else
        {
            ReadCustomClock(_customTimeProvider, out timestamp, out monotonicTime);
        }
    }

    public DateTimeOffset GetUtcNow()
    {
        ReadClock(out var timestamp, out _);
        return timestamp;
    }

    private void ReadCustomClock(TimeProvider timeProvider, out DateTimeOffset timestamp, out TimeSpan? monotonicTime)
    {
        try
        {
            timestamp = timeProvider.GetUtcNow();
            monotonicTime = IncludesMonotonicTime ? timeProvider.GetElapsedTime(0) : null;
        }
        catch (Exception exception)
        {
            // A log call must not throw because of the clock of the application
            timestamp = DateTimeOffset.UtcNow;
            monotonicTime = null;
            Errors.Report(null, LogErrorKind.Internal, exception);
        }
    }

    public long NextSequenceId() => Interlocked.Increment(ref _sequenceId.Value);

    /// <summary>
    /// Makes a message tell that messages were dropped.
    /// </summary>
    internal void InitializeDropNotice(LogMessageInternal message, long droppedCount)
    {
        message.Initialize(
            LogThreadState.Current,
            LogManager.InternalLogger,
            LogLevel.Warn,
            this,
            NextSequenceId(),
            LogManager.MessagesDroppedEventId,
            attachment: null,
            properties: default,
            "{DroppedMessages} log messages were dropped because the logging queue was full",
            isMarkup: false,
            textCapacity: 0);
        message.AppendValue(droppedCount, alignment: 0, format: null, "DroppedMessages");
        message.AppendText(" log messages were dropped because the logging queue was full");
    }

    /// <summary>
    /// Gets a message to fill, or counts a dropped message.
    /// </summary>
    public abstract bool TryRent(LogThreadState thread, LogLevel level, LoggerOverflowMode overflowMode, [NotNullWhen(true)] out LogMessageInternal? message);

    /// <summary>
    /// Returns a rental whose initialization failed, before ownership was transferred to a processor.
    /// </summary>
    public virtual void ReturnUnsubmitted(LogThreadState thread, LogMessageInternal message) => thread.ReturnMessage(message);

    /// <summary>
    /// Processes a message. The caller has entered the current generation and must not use the message afterwards.
    /// </summary>
    public abstract void Log(LogMessageInternal message, LogWriter[] writers, LoggerOverflowMode overflowMode);

    /// <summary>
    /// Gets the generation in use.
    /// </summary>
    public LogConfigurationGeneration Generation => _generation;

    /// <summary>
    /// Flushes all writers after the messages already logged. A writer must not call this method.
    /// </summary>
    public abstract bool Flush(TimeSpan timeout);

    /// <summary>
    /// Publishes the writers of a new configuration.
    /// </summary>
    /// <param name="generation">The new generation.</param>
    /// <param name="dropNoticeWriters">The writers that receive the notice of dropped messages.</param>
    public virtual void SetGeneration(LogConfigurationGeneration generation, LogWriter[] dropNoticeWriters)
        => _generation = generation;

    /// <summary>
    /// Adds a retirement, after the previous ones. This method runs no writer.
    /// </summary>
    public abstract void Retire(LogRetirement retirement);

    /// <summary>
    /// Completes the pending retirements that can be, or wakes the thread that does it.
    /// </summary>
    public abstract void ServiceRetirements();

    /// <summary>
    /// Waits for the final retirement.
    /// </summary>
    public abstract LogShutdownResult Shutdown(LogRetirement retirement, TimeSpan timeout);
}
