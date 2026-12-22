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
    private Thread? _retirementThread;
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
        var deadline = LogDeadline.FromTimeout(timeout);
        LogRetirement? pendingRetirement;
        lock (_retirements)
        {
            pendingRetirement = _retirements.LastOrDefault();
        }

        var thread = LogThreadState.Current;
        while (true)
        {
            var generation = Generation;
            if (generation.TryEnter(thread, out var isNested))
            {
                bool success;
                try
                {
                    success = LogMessageDispatcher.Flush(generation.Writers, Errors, deadline);
                }
                finally
                {
                    generation.Exit(thread, isNested);
                }

                // A removed writer is no longer in Generation.Writers, but still owns earlier messages.
                return success && (pendingRetirement is null ||
                    (pendingRetirement.Wait(LogDeadline.GetRemaining(deadline)) && pendingRetirement.Succeeded));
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
        lock (_retirements)
        {
            if (_retirements.Count == 0)
            {
                return;
            }

            if (_retirementThread is null)
            {
                // Cleanup must neither bypass the caller's timeout nor depend on an available thread-pool worker.
                _retirementThread = new Thread(RunRetirements)
                {
                    IsBackground = true,
                    Name = "XenoAtom.Logging.SyncRetirement"
                };
                _retirementThread.UnsafeStart();
            }

            Monitor.Pulse(_retirements);
        }
    }

    private void RunRetirements()
    {
        while (true)
        {
            LogRetirement? retirement;
            lock (_retirements)
            {
                // Keep FIFO order: older generations can still use writers removed by a later configuration.
                while (!_retirements.TryPeek(out retirement) || !retirement.IsQuiescent)
                {
                    Monitor.Wait(_retirements);
                }
            }

            var success = LogMessageDispatcher.FlushAndDispose(retirement.Writers, Errors, LogDeadline.FromTimeout(ShutdownTimeout));
            lock (_retirements)
            {
                _retirements.Dequeue();
            }

            retirement.Complete(success);
            if (retirement.IsFinal)
            {
                return;
            }
        }
    }

    public override LogShutdownResult Shutdown(LogRetirement retirement, TimeSpan timeout)
    {
        ServiceRetirements();

        // When a writer shuts logging down, the writers are closed once its log call ends
        if (LogThreadState.Current.Depth > 0)
        {
            return new LogShutdownResult(retirement.Wait(TimeSpan.Zero) && retirement.Succeeded, 0);
        }

        if (retirement.Wait(timeout))
        {
            return new LogShutdownResult(retirement.Succeeded, 0);
        }

        Errors.Report(null, LogErrorKind.Shutdown, new TimeoutException($"A writer was still in use after the shutdown timeout ({timeout.TotalMilliseconds:0} ms)."));
        return new LogShutdownResult(false, 0);
    }
}
