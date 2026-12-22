// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// The base class for a log writer.
/// </summary>
/// <remarks>
/// <para>
/// The <see cref="LogManager"/> owns the writers of its configuration: it flushes and disposes them when logging is shut
/// down, or when <see cref="LogManagerConfig.ApplyChanges"/> finds that they were removed.
/// </para>
/// <para>
/// In synchronous mode, <see cref="Log"/> and <see cref="Flush()"/> can be called concurrently. In asynchronous mode, a
/// single thread makes all calls. A writer that throws does not affect the other writers.
/// </para>
/// <para>
/// Configure filters before initialization and avoid mutating filter collections while logging is active.
/// </para>
/// </remarks>
public abstract class LogWriter : IDisposable
{
    private volatile FrozenFilters? _filters; // Snapshot used while logging, null without filters
    private volatile bool _needsFlush;
    private long _errorCount;

    /// <summary>
    /// Default formatter buffer size used by writers.
    /// </summary>
    public const int DefaultFormatterBufferSize = 16384;

    /// <summary>
    /// Default constructor for <see cref="LogWriter"/>.
    /// </summary>
    protected LogWriter()
    {
    }

    /// <summary>
    /// The minimum level this writer will log
    /// </summary>
    public LogLevel MinimumLevel { get; init; } = LogLevel.All;
    
    /// <summary>
    /// Gets the filters to accept a log message. By default, if no accept filters are defined, all log messages are accepted.
    /// </summary>
    /// <remarks>
    /// Mutate this collection only during configuration updates, then call <see cref="LogManagerConfig.ApplyChanges"/>.
    /// </remarks>
    public List<LogFilter> AcceptFilters { get; } = new();

    /// <summary>
    /// Gets the filters to reject a log message. By default, if no reject filters are defined, no log messages are rejected.
    /// </summary>
    /// <remarks>
    /// The reject filters are applied before the accept filters and will return immediately if a filter rejects the log message.
    /// Mutate this collection only during configuration updates, then call <see cref="LogManagerConfig.ApplyChanges"/>.
    /// </remarks>
    public List<LogFilter> RejectFilters { get; } = new();

    /// <summary>
    /// Gets the number of exceptions thrown by this writer or its filters.
    /// </summary>
    public long ErrorCount => Interlocked.Read(ref _errorCount);

    /// <summary>
    /// Disposes this writer.
    /// </summary>
    public virtual void Dispose()
    {
    }

    /// <summary>
    /// Writes what this writer still buffers.
    /// </summary>
    public virtual void Flush()
    {
    }

    /// <summary>
    /// Writes what this writer still buffers, within a timeout.
    /// </summary>
    /// <param name="timeout">The maximum time to wait. The default implementation ignores it and calls <see cref="Flush()"/>.</param>
    /// <returns><see langword="true"/> if everything was written; <see langword="false"/> if the timeout elapsed first.</returns>
    public virtual bool Flush(TimeSpan timeout)
    {
        Flush();
        return true;
    }

    /// <summary>
    /// Called when a batch of messages ends, if this writer received at least one message of the batch.
    /// </summary>
    /// <remarks>
    /// A batch ends when the asynchronous queue is empty, after <see cref="LogManagerConfig.AsyncBatchSize"/> messages or after
    /// <see cref="LogManagerConfig.AsyncFlushInterval"/>, and in both modes after a message at
    /// <see cref="LogManagerConfig.FlushLevel"/>. The default implementation calls <see cref="Flush()"/>. A writer to a
    /// database can commit one transaction here.
    /// </remarks>
    protected internal virtual void OnBatchCompleted() => Flush();

    /// <summary>
    /// Takes a snapshot of the filters, called by <see cref="LogManager"/> when a configuration is applied.
    /// </summary>
    internal void FreezeFilters()
        => _filters = AcceptFilters.Count > 0 || RejectFilters.Count > 0 ? new FrozenFilters([.. AcceptFilters], [.. RejectFilters]) : null;

    internal void IncrementErrorCount() => Interlocked.Increment(ref _errorCount);

    /// <summary>
    /// Determines whether this writer received a message since the last call to this method.
    /// </summary>
    internal bool TakeNeedsFlush()
    {
        if (!_needsFlush)
        {
            return false;
        }

        _needsFlush = false;
        return true;
    }

    /// <summary>
    /// Logs a message to this writer.
    /// </summary>
    /// <param name="logMessage">The message to log.</param>
    /// <remarks>
    /// Implementations must be thread-safe. In synchronous mode, this method is called concurrently from the threads that log.
    /// The message is only valid during the call.
    /// </remarks>
    protected abstract void Log(LogMessage logMessage);

    /// <summary>
    /// Logs a message taking into account the level of this writer and the filters.
    /// </summary>
    /// <param name="logMessage">The message to log</param>
    internal void LogInternal(LogMessage logMessage)
    {
        if (logMessage.Level < MinimumLevel)
        {
            return;
        }

        if (_filters is { } filters && !filters.Accepts(logMessage))
        {
            return;
        }

        if (!_needsFlush)
        {
            _needsFlush = true;
        }

        Log(logMessage);
    }

    private sealed class FrozenFilters(LogFilter[] acceptFilters, LogFilter[] rejectFilters)
    {
        public bool Accepts(LogMessage logMessage)
        {
            foreach (var filter in rejectFilters)
            {
                if (filter(logMessage))
                {
                    return false;
                }
            }

            foreach (var filter in acceptFilters)
            {
                if (filter(logMessage))
                {
                    return true;
                }
            }

            return acceptFilters.Length == 0;
        }
    }
}
