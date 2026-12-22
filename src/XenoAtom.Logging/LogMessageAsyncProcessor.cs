// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace XenoAtom.Logging;

/// <summary>
/// Processes log messages asynchronously on a background thread.
/// </summary>
internal sealed class LogMessageAsyncProcessor : LogMessageProcessor
{
    private readonly LogMessageQueueWorker _worker;

    internal LogMessageAsyncProcessor(LogManagerConfig config) : base(config)
    {
        _worker = new LogMessageQueueWorker(
            new LogMessageQueueOptions(
                "XenoAtom.Logging.AsyncProcessor",
                config.AsyncLogMessageQueueCapacity,
                config.AsyncBatchSize,
                config.AsyncFlushInterval,
                config.AsyncFlushOnIdle,
                config.FlushLevel,
                config.ShutdownTimeout),
            Errors,
            InitializeDropNotice);
    }

    public override long DroppedCount => _worker.DroppedCount;

    public int QueueLength => _worker.Count;

    public int QueueCapacity => _worker.Capacity;

    public void Start() => _worker.Start();

    public override bool TryRent(LogThreadState thread, LogLevel level, LoggerOverflowMode overflowMode, [NotNullWhen(true)] out LogMessageInternal? message)
        => _worker.TryRent(thread.Depth, level, overflowMode, out message);

    public override void ReturnUnsubmitted(LogThreadState thread, LogMessageInternal message) => _worker.ReturnUnsubmitted(message);

    public override void Log(LogMessageInternal message, LogWriter[] writers, LoggerOverflowMode overflowMode)
    {
        message.Writers = writers;
        _worker.Enqueue(message, overflowMode);
    }

    public override bool Flush(TimeSpan timeout) => _worker.Flush(timeout);

    public override void SetGeneration(LogConfigurationGeneration generation, LogWriter[] dropNoticeWriters)
    {
        base.SetGeneration(generation, dropNoticeWriters);
        _worker.SetWriters(generation.Writers, dropNoticeWriters);
    }

    public override void Retire(LogRetirement retirement) => _worker.Retire(retirement);

    public override void ServiceRetirements() => _worker.Wake();

    public override LogShutdownResult Shutdown(LogRetirement retirement, TimeSpan timeout)
        // A writer that shuts logging down cannot wait for itself: the background thread finishes on its own
        => LogThreadState.Current.Depth > 0 ? new LogShutdownResult(false, 0) : _worker.Shutdown(retirement, timeout);
}
