// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.ExceptionServices;

namespace XenoAtom.Logging;

/// <summary>
/// Processes log messages synchronously on the calling thread.
/// </summary>
internal sealed class LogMessageSyncProcessor : LogMessageProcessor
{
    private readonly bool _throwOnWriterError;
    private readonly Queue<LogRetirement> _retirements = new();
    private long _droppedCount;

    internal LogMessageSyncProcessor(LogManagerConfig config) : base(config)
    {
        _throwOnWriterError = config.ThrowOnWriterError;
    }

    public override long DroppedCount => Interlocked.Read(ref _droppedCount);

    public override bool TryRent(LogThreadState thread, LogLevel level, LoggerOverflowMode overflowMode, [NotNullWhen(true)] out LogMessageInternal? message)
    {
        if (thread.Depth >= LogThreadState.MaxNestingDepth)
        {
            Interlocked.Increment(ref _droppedCount);
            message = null;
            return false;
        }

        message = thread.RentMessage();
        return true;
    }

    public override void Log(LogMessageInternal message, LogWriter[] writers, LoggerOverflowMode overflowMode)
    {
        var thread = message.LoggingThread;
        var exception = LogMessageDispatcher.Dispatch(thread, message, writers, Errors);
        if (message.Level >= FlushLevel)
        {
            LogMessageDispatcher.CompleteBatch(writers, Errors);
        }

        thread.ReturnMessage(message);

        if (exception is not null && _throwOnWriterError)
        {
            ExceptionDispatchInfo.Throw(exception);
        }
    }

    public override bool Flush(TimeSpan timeout)
    {
        var thread = LogThreadState.Current;
        while (true)
        {
            var generation = Generation;
            if (generation.TryEnter(thread, out var isNested))
            {
                try
                {
                    return LogMessageDispatcher.Flush(generation.Writers, Errors, LogDeadline.FromTimeout(timeout));
                }
                finally
                {
                    generation.Exit(thread, isNested);
                }
            }

            if (generation == Generation)
            {
                // Logging was shut down, which flushes the writers
                return false;
            }
        }
    }

    public override void Retire(LogRetirement retirement)
    {
        lock (_retirements)
        {
            _retirements.Enqueue(retirement);
        }
    }

    public override void ServiceRetirements()
    {
        while (true)
        {
            LogRetirement? retirement;
            lock (_retirements)
            {
                // Retirements complete in order, because a call that uses an old generation can still reach a writer
                // that a later configuration removed.
                if (!_retirements.TryPeek(out retirement) || retirement.IsClaimed || !retirement.IsQuiescent)
                {
                    return;
                }

                retirement.IsClaimed = true;
            }

            LogMessageDispatcher.FlushAndDispose(retirement.Writers, Errors, LogDeadline.FromTimeout(ShutdownTimeout));

            lock (_retirements)
            {
                _retirements.Dequeue();
            }

            retirement.Complete();
        }
    }

    public override LogShutdownResult Shutdown(LogRetirement retirement, TimeSpan timeout)
    {
        ServiceRetirements();

        // When a writer shuts logging down, the writers are closed once its log call ends
        if (LogThreadState.Current.Depth > 0)
        {
            return new LogShutdownResult(retirement.Wait(TimeSpan.Zero), 0);
        }

        if (retirement.Wait(timeout))
        {
            return new LogShutdownResult(true, 0);
        }

        Errors.Report(null, LogErrorKind.Shutdown, new TimeoutException($"A writer was still in use after the shutdown timeout ({timeout.TotalMilliseconds:0} ms)."));
        return new LogShutdownResult(false, 0);
    }
}
