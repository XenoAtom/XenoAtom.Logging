// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging.Writers;

/// <summary>
/// Runs another writer on a thread of its own, with its own queue, so that a slow writer does not delay the others.
/// </summary>
/// <remarks>
/// <para>
/// It works in synchronous and asynchronous modes. The level and the filters of both writers apply. This writer owns the other
/// one, which must not also be in the configuration: it flushes and disposes it.
/// </para>
/// <para>
/// Errors of the other writer go to <see cref="LogManagerConfig.ErrorHandler"/>.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// config.RootLogger.Writers.Add(new StreamLogWriter(serialConsole));
/// config.RootLogger.Writers.Add(new AsyncLogWriter(databaseWriter, new AsyncLogWriterOptions { FlushOnIdle = false }));
/// </code>
/// </example>
public sealed class AsyncLogWriter : LogWriter
{
    private readonly LogMessageQueueWorker _worker;
    private readonly LogWriter[] _writers;
    private readonly LoggerOverflowMode _overflowMode;
    private readonly TimeSpan _shutdownTimeout;
    private readonly LogRetirement _retirement;
    private volatile LogMessageProcessor? _processor;
    private int _isDisposed;
    private int _activeProducers;
    private int _retirementRequested;

    /// <summary>
    /// Creates a writer with the default options.
    /// </summary>
    /// <param name="writer">The writer to run on another thread.</param>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is <see langword="null"/>.</exception>
    public AsyncLogWriter(LogWriter writer) : this(writer, new AsyncLogWriterOptions())
    {
    }

    /// <summary>
    /// Creates a writer.
    /// </summary>
    /// <param name="writer">The writer to run on another thread.</param>
    /// <param name="options">The options, which are read by this constructor only.</param>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of range.</exception>
    public AsyncLogWriter(LogWriter writer, AsyncLogWriterOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentOutOfRangeException.ThrowIfLessThan(options.QueueCapacity, 1, nameof(options.QueueCapacity));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(options.QueueCapacity, 1 << 30, nameof(options.QueueCapacity));
        ArgumentOutOfRangeException.ThrowIfLessThan(options.BatchSize, 1, nameof(options.BatchSize));
        ArgumentOutOfRangeException.ThrowIfLessThan(options.FlushInterval, TimeSpan.Zero, nameof(options.FlushInterval));
        LogDeadline.Validate(options.ShutdownTimeout, nameof(options.ShutdownTimeout));

        Writer = writer;
        _writers = [writer];
        _retirement = new LogRetirement(null, _writers, isFinal: true);
        _overflowMode = options.OverflowMode;
        _shutdownTimeout = options.ShutdownTimeout;
        _worker = new LogMessageQueueWorker(
            new LogMessageQueueOptions(
                $"XenoAtom.Logging.{writer.GetType().Name}",
                options.QueueCapacity,
                options.BatchSize,
                options.FlushInterval,
                options.FlushOnIdle,
                options.FlushLevel,
                options.ShutdownTimeout),
            new LogErrorReporter(() => _processor is { } processor ? processor.Errors.Forward : null),
            (message, droppedCount) => (_processor ?? StandaloneContext.Processor).InitializeDropNotice(message, droppedCount));
        _worker.SetWriters(_writers, _writers);
        writer.FreezeFilters();
        _worker.Start();
    }

    /// <summary>
    /// Gets the writer that runs on another thread.
    /// </summary>
    public LogWriter Writer { get; }

    /// <summary>
    /// Gets the number of messages in the queue.
    /// </summary>
    public int QueueLength => _worker.Count;

    /// <summary>
    /// Gets the number of messages that <see cref="Writer"/> did not receive because the queue was full or because it was disposed.
    /// </summary>
    public long DroppedMessages => _worker.DroppedCount;

    /// <summary>
    /// Waits until the messages in the queue are written, and flushes <see cref="Writer"/>.
    /// </summary>
    public override void Flush() => Flush(_shutdownTimeout);

    /// <summary>
    /// Waits until the messages in the queue are written, and flushes <see cref="Writer"/>.
    /// </summary>
    /// <param name="timeout">The maximum time to wait, or <see cref="Timeout.InfiniteTimeSpan"/>.</param>
    /// <returns><see langword="true"/> if everything was flushed within the timeout and without error.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeout"/> is negative or too long.</exception>
    public override bool Flush(TimeSpan timeout)
    {
        LogDeadline.Validate(timeout, nameof(timeout));
        return _worker.Flush(timeout);
    }

    /// <summary>
    /// Writes the messages in the queue, within <see cref="AsyncLogWriterOptions.ShutdownTimeout"/>, then flushes and disposes
    /// <see cref="Writer"/>.
    /// </summary>
    public override void Dispose()
    {
        if (Interlocked.Exchange(ref _isDisposed, 1) != 0)
        {
            return;
        }

        TryRetire();
        _worker.Shutdown(_retirement, _shutdownTimeout);
    }

    internal override void Configure(LogMessageProcessor processor)
    {
        base.Configure(processor);
        Writer.Configure(processor);
        _processor = processor;
    }

    /// <summary>
    /// Does nothing: the queue has its own batches.
    /// </summary>
    protected internal override void OnBatchCompleted()
    {
    }

    /// <inheritdoc />
    protected override void Log(LogMessage logMessage)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _isDisposed) != 0, this);
        Interlocked.Increment(ref _activeProducers);
        try
        {
            // Dispose may have stopped admission between the first check and the increment.
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _isDisposed) != 0, this);
            var source = logMessage.Internal;
            if (source.Level < Writer.MinimumLevel || !_worker.TryRent(source.NestingDepth, source.Level, _overflowMode, out var message))
            {
                return;
            }

            message.Initialize(source);
            message.Writers = _writers;
            _worker.Enqueue(message, _overflowMode);
        }
        finally
        {
            if (Interlocked.Decrement(ref _activeProducers) == 0 && Volatile.Read(ref _isDisposed) != 0)
            {
                TryRetire();
            }
        }
    }

    private void TryRetire()
    {
        // The retirement ticket must include producers still copying a message or waiting for queue space.
        // Do not hold a lock across Enqueue: a blocking producer must be released by the worker during shutdown.
        if (Volatile.Read(ref _activeProducers) == 0 && Interlocked.Exchange(ref _retirementRequested, 1) == 0)
        {
            _worker.Retire(_retirement);
        }
    }

    // Direct Dispatch is also supported before LogManager is initialized. Create this context only if a standalone
    // queue needs a drop notice, rather than starting a manager or allocating another processor for every writer.
    private static class StandaloneContext
    {
        internal static readonly LogMessageProcessor Processor = new LogMessageSyncProcessor(new LogManagerConfig());
    }
}
