// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace XenoAtom.Logging;

/// <summary>
/// The settings of a <see cref="LogMessageQueueWorker"/>.
/// </summary>
internal readonly record struct LogMessageQueueOptions(
    string ThreadName,
    int Capacity,
    int BatchSize,
    TimeSpan FlushInterval,
    bool FlushOnIdle,
    LogLevel FlushLevel,
    TimeSpan ShutdownTimeout);

/// <summary>
/// A bounded queue of messages with the background thread that gives them to writers.
/// </summary>
/// <remarks>
/// Only the background thread runs writers: it dispatches messages, ends batches, flushes and disposes. A writer is therefore
/// never disposed while it is in use, even when the caller of a shutdown stopped waiting.
/// </remarks>
internal sealed class LogMessageQueueWorker
{
    private const int MaxProducerWakeInterval = 64;
    private const int DropNoticeIntervalInMilliseconds = 1000;

    // Waking a sleeping thread costs a producer much more than queuing a message, so spin a little before sleeping
    private static readonly int IdleSpinCount = Environment.ProcessorCount == 1 ? 0 : 35;

    private static readonly TimeSpan AbandonGracePeriod = TimeSpan.FromMilliseconds(500);

    private readonly LogMessageQueueOptions _options;
    private readonly LogErrorReporter _errors;
    private readonly Action<LogMessageInternal, long> _initializeDropNotice;
    private readonly MpscBoundedQueue<LogMessageInternal> _queue;
    private readonly LogMessageInternalPool _pool;
    private readonly int _lowLevelLimit;
    private readonly int _producerWakeInterval;
    private readonly long _flushInterval;
    private readonly Thread _thread;

    // Producers waiting for room
    private readonly object _roomLock = new();
    private int _roomWaiterCount;

    // The background thread waiting for work
    private readonly object _wakeLock = new();
    private bool _wakeSignaled;
    private int _isWaiting;

    // Requests to the background thread
    private readonly object _requestLock = new();
    private readonly List<FlushRequest> _flushRequests = [];
    private readonly Queue<LogRetirement> _retirements = new();
    private volatile bool _hasRequests;
    private bool _exited;

    private volatile LogWriter[] _writers = [];
    private volatile LogWriter[] _dropNoticeWriters = [];
    private volatile bool _abandoned;
    private readonly StripedCounter _silentDropCount = new();
    private readonly StripedCounter _notifiedDropCount = new();
    private volatile bool _hasDropToNotify;
    private long _lostCount;

    // State of the background thread
    private long _processedCount;
    private int _processedSinceProducerWake;
    private int _batchCount;
    private long _batchStart;
    private int _batchNestingDepth;
    private bool _batchIsFromErrorHandler;
    private bool _batchHasDropNotice;
    private long _lastDropNotice = long.MinValue / 2;
    private long _dropCountInNotices;
    private bool _isWritingDropNotice;
    private LogThreadState _threadState = null!;

    /// <summary>
    /// Creates a worker, to start with <see cref="Start"/>.
    /// </summary>
    /// <param name="options">The settings.</param>
    /// <param name="errors">Receives the errors of the writers.</param>
    /// <param name="initializeDropNotice">Fills a message that tells the number of dropped messages.</param>
    public LogMessageQueueWorker(LogMessageQueueOptions options, LogErrorReporter errors, Action<LogMessageInternal, long> initializeDropNotice)
    {
        _initializeDropNotice = initializeDropNotice;
        _options = options;
        _errors = errors;
        _queue = new MpscBoundedQueue<LogMessageInternal>(options.Capacity);
        _pool = new LogMessageInternalPool(options.Capacity);
        // The last eighth of the queue is for warnings and errors, so that a flood of less important messages cannot push them out
        _lowLevelLimit = options.Capacity - (options.Capacity / 8);
        _producerWakeInterval = Math.Clamp(options.Capacity / 4, 1, MaxProducerWakeInterval);
        _flushInterval = Math.Max(0, (long)Math.Min(options.FlushInterval.TotalMilliseconds, int.MaxValue));
        _thread = new Thread(Run)
        {
            IsBackground = true,
            Name = options.ThreadName
        };
    }

    public int Count => _queue.Count;

    public int Capacity => _queue.Capacity;

    public long DroppedCount => _silentDropCount.Sum() + _notifiedDropCount.Sum();

    public void Start() => _thread.Start();

    /// <summary>
    /// Sets the writers whose batches this worker completes, and those that receive the notice of dropped messages.
    /// </summary>
    public void SetWriters(LogWriter[] writers, LogWriter[] dropNoticeWriters)
    {
        _writers = writers;
        _dropNoticeWriters = dropNoticeWriters;
    }

    /// <summary>
    /// Gets a message to fill, or counts a dropped message when the queue is full.
    /// </summary>
    public bool TryRent(int nestingDepth, LogLevel level, LoggerOverflowMode overflowMode, [NotNullWhen(true)] out LogMessageInternal? message)
    {
        // Checked before formatting to make a drop cheap. A blocking caller waits only once the message is ready.
        if (nestingDepth >= LogThreadState.MaxNestingDepth ||
            (!IsBlocking(overflowMode, nestingDepth) && !_queue.HasRoom(GetLimit(level))))
        {
            CountDrop(overflowMode);
            message = null;
            return false;
        }

        message = _pool.Rent();
        return true;
    }

    /// <summary>
    /// Returns a rental that was never submitted.
    /// </summary>
    public void ReturnUnsubmitted(LogMessageInternal message) => _pool.Return(message);

    /// <summary>
    /// Queues a message for its <see cref="LogMessageInternal.Writers"/>. The caller must not use it afterwards.
    /// </summary>
    public bool Enqueue(LogMessageInternal message, LoggerOverflowMode overflowMode)
    {
        var limit = GetLimit(message.Level);
        if (!_abandoned &&
            (_queue.TryEnqueue(message, limit) ||
             (IsBlocking(overflowMode, message.NestingDepth) && EnqueueWhenRoom(message, limit))))
        {
            // The fence orders the publication of the message before the read of _isWaiting. Wait() does the reverse.
            Interlocked.MemoryBarrier();
            if (Volatile.Read(ref _isWaiting) != 0 && Interlocked.Exchange(ref _isWaiting, 0) != 0)
            {
                Wake();
            }

            return true;
        }

        _pool.Return(message);
        CountDrop(overflowMode);
        return false;
    }

    /// <summary>
    /// Waits until the messages already queued are written and all writers are flushed.
    /// </summary>
    public bool Flush(TimeSpan timeout)
    {
        // The background thread cannot wait for itself
        if (Thread.CurrentThread == _thread)
        {
            return false;
        }

        var request = new FlushRequest(_queue.EnqueuedCount, LogDeadline.FromTimeout(timeout));
        lock (_requestLock)
        {
            if (_exited)
            {
                return false;
            }

            request.Retirement = _retirements.LastOrDefault();
            _flushRequests.Add(request);
            _hasRequests = true;
        }

        Wake();
        return request.Completed.Wait(timeout) && request.Result;
    }

    /// <summary>
    /// Adds a request to flush and dispose writers, handled after the previous ones and after the messages queued for them.
    /// </summary>
    public void Retire(LogRetirement retirement)
    {
        lock (_requestLock)
        {
            _retirements.Enqueue(retirement);
            _hasRequests = true;
        }

        Wake();
    }

    /// <summary>
    /// Wakes the background thread because a retirement may have become possible.
    /// </summary>
    public void Wake()
    {
        lock (_wakeLock)
        {
            _wakeSignaled = true;
            Monitor.Pulse(_wakeLock);
        }
    }

    /// <summary>
    /// Waits for the final retirement, then gives up on the messages that remain.
    /// </summary>
    public LogShutdownResult Shutdown(LogRetirement retirement, TimeSpan timeout)
    {
        // The background thread cannot wait for itself: it finishes on its own
        if (Thread.CurrentThread == _thread)
        {
            return new LogShutdownResult(false, 0);
        }

        if (retirement.Wait(timeout))
        {
            return new LogShutdownResult(retirement.Succeeded, Interlocked.Read(ref _lostCount));
        }

        // From here the background thread discards messages, which lets it reach the disposal of the writers quickly
        // unless a writer is stuck.
        _abandoned = true;
        lock (_roomLock)
        {
            Monitor.PulseAll(_roomLock);
        }

        Wake();
        var closed = retirement.Wait(AbandonGracePeriod);
        var lostCount = Interlocked.Read(ref _lostCount) + (closed ? 0 : _queue.Count);
        _errors.Report(null, LogErrorKind.Shutdown, new TimeoutException(
            $"The logging queue was not empty after the shutdown timeout ({timeout.TotalMilliseconds:0} ms): {lostCount} messages were lost."));
        return new LogShutdownResult(closed && retirement.Succeeded, lostCount);
    }

    // A message logged by a writer never blocks: the thread that would make room may be the one waiting.
#pragma warning disable CS0618 // Allocate has always behaved as Block
    private static bool IsBlocking(LoggerOverflowMode overflowMode, int nestingDepth)
        => nestingDepth == 0 && overflowMode is LoggerOverflowMode.Block or LoggerOverflowMode.Allocate;
#pragma warning restore CS0618

    private int GetLimit(LogLevel level) => level >= LogLevel.Warn ? _queue.Capacity : _lowLevelLimit;

    private void CountDrop(LoggerOverflowMode overflowMode)
    {
        if (_abandoned)
        {
            _silentDropCount.Increment();
            Interlocked.Increment(ref _lostCount);
        }
        else if (overflowMode == LoggerOverflowMode.Drop || (Thread.CurrentThread == _thread && _isWritingDropNotice))
        {
            _silentDropCount.Increment();
        }
        else
        {
            // Incremented before the flag is read, and read by WriteDropNotice() after the flag is cleared
            _notifiedDropCount.Increment();
            if (!_hasDropToNotify)
            {
                _hasDropToNotify = true;
                // Recursive drops can occur on another writer's thread while this queue is empty and asleep.
                // There may be no later enqueue to wake the worker for the notice.
                Wake();
            }
        }
    }

    private bool EnqueueWhenRoom(LogMessageInternal message, int limit)
    {
        var spinWait = new SpinWait();
        while (!spinWait.NextSpinWillYield)
        {
            spinWait.SpinOnce();
            if (_queue.TryEnqueue(message, limit))
            {
                return true;
            }
        }

        try
        {
            lock (_roomLock)
            {
                // The full fence orders the increment before the check of the queue. WakeProducers() does the reverse.
                Interlocked.Increment(ref _roomWaiterCount);
                try
                {
                    while (!_abandoned)
                    {
                        if (_queue.TryEnqueue(message, limit))
                        {
                            return true;
                        }

                        Monitor.Wait(_roomLock);
                    }

                    return false;
                }
                finally
                {
                    Interlocked.Decrement(ref _roomWaiterCount);
                }
            }
        }
        catch (ThreadInterruptedException)
        {
            // Logging must not throw: leave the interruption to the next wait of the caller
            Thread.CurrentThread.Interrupt();
            return false;
        }
    }

    private void Run()
    {
        _threadState = LogThreadState.Current;
        var spinWait = new SpinWait();
        while (true)
        {
            try
            {
                var isIdle = false;
                if (_queue.TryDequeue(out var message))
                {
                    Process(message);
                    spinWait.Reset();
                }
                else
                {
                    WakeProducers();
                    if (_options.FlushOnIdle && spinWait.NextSpinWillYield)
                    {
                        CompleteBatch();
                    }

                    isIdle = spinWait.Count >= IdleSpinCount;
                    if (!isIdle)
                    {
                        spinWait.SpinOnce(-1);
                    }
                }

                CompleteBatchIfDue();
                if (_hasRequests && ServiceRequests())
                {
                    return;
                }

                if (isIdle && !_queue.HasItem)
                {
                    Wait(GetWaitTimeout());
                    spinWait.Reset();
                }
            }
            catch (Exception exception)
            {
                // Writers are already isolated, so this is unexpected. The thread must survive in any case.
                _errors.Report(null, LogErrorKind.Internal, exception);
            }
        }
    }

    private void Process(LogMessageInternal message)
    {
        try
        {
            if (_abandoned)
            {
                _silentDropCount.Increment();
                Interlocked.Increment(ref _lostCount);
                return;
            }

            AddToBatch(message);
            LogMessageDispatcher.Dispatch(_threadState, message, message.Writers, _errors);
            if (message.Level >= _options.FlushLevel)
            {
                CompleteBatch();
            }
        }
        finally
        {
            _processedCount++;
            _pool.Return(message);
        }

        if (++_processedSinceProducerWake >= _producerWakeInterval)
        {
            WakeProducers();
        }
    }

    private void WakeProducers()
    {
        _processedSinceProducerWake = 0;
        // The fence orders the release of queue slots before the read of the count. EnqueueWhenRoom() does the reverse.
        Interlocked.MemoryBarrier();
        if (Volatile.Read(ref _roomWaiterCount) != 0)
        {
            lock (_roomLock)
            {
                Monitor.PulseAll(_roomLock);
            }
        }
    }

    private void CompleteBatchIfDue()
    {
        if (_batchCount >= _options.BatchSize ||
            (_batchCount > 0 && Environment.TickCount64 - _batchStart >= _flushInterval))
        {
            CompleteBatch();
        }

        if (_hasDropToNotify && Environment.TickCount64 - _lastDropNotice >= DropNoticeIntervalInMilliseconds)
        {
            WriteDropNotice();
            CompleteBatch();
        }
    }

    private void CompleteBatch()
    {
        if (_batchCount == 0)
        {
            return;
        }

        var previousDepth = _threadState.Depth;
        var wasInErrorHandler = _threadState.IsInErrorHandler;
        var wasWritingDropNotice = _isWritingDropNotice;
        _threadState.Depth = Math.Max(previousDepth, _batchNestingDepth);
        _threadState.IsInErrorHandler |= _batchIsFromErrorHandler;
        _isWritingDropNotice |= _batchHasDropNotice;
        _batchCount = 0;
        try
        {
            // Batch callbacks run later than Dispatch, but must retain the origin of their messages. Otherwise a
            // callback that logs starts at depth zero every time and can feed itself indefinitely.
            LogMessageDispatcher.CompleteBatch(_writers, _errors);
        }
        finally
        {
            _threadState.Depth = previousDepth;
            _threadState.IsInErrorHandler = wasInErrorHandler;
            _isWritingDropNotice = wasWritingDropNotice;
        }
    }

    private void AddToBatch(LogMessageInternal message)
    {
        if (_batchCount == 0)
        {
            _batchStart = Environment.TickCount64;
            _batchNestingDepth = message.NestingDepth;
            _batchIsFromErrorHandler = message.IsFromErrorHandler;
            _batchHasDropNotice = false;
        }
        else
        {
            _batchNestingDepth = Math.Max(_batchNestingDepth, message.NestingDepth);
            _batchIsFromErrorHandler &= message.IsFromErrorHandler;
        }

        _batchCount++;
    }

    private void WriteDropNotice()
    {
        if (!_hasDropToNotify)
        {
            return;
        }

        _hasDropToNotify = false;
        Interlocked.MemoryBarrier();
        var totalCount = _notifiedDropCount.Sum();
        var count = totalCount - _dropCountInNotices;
        if (count == 0)
        {
            return;
        }

        _dropCountInNotices = totalCount;

        _lastDropNotice = Environment.TickCount64;
        if (_dropNoticeWriters.Length == 0)
        {
            return;
        }

        var message = _pool.Rent();
        _isWritingDropNotice = true;
        try
        {
            _initializeDropNotice(message, count);
            // A notice must not start another chain of nested messages and notices. Recursive attempts are counted,
            // but do not produce another notice about the notice itself.
            message.NestingDepth = LogThreadState.MaxNestingDepth - 1;
            AddToBatch(message);
            _batchHasDropNotice = true;
            LogMessageDispatcher.Dispatch(_threadState, message, _dropNoticeWriters, _errors);
        }
        finally
        {
            _isWritingDropNotice = false;
            _pool.Return(message);
        }
    }

    /// <summary>
    /// Handles the requests that can be.
    /// </summary>
    /// <returns><see langword="true"/> if the thread must end.</returns>
    private bool ServiceRequests()
    {
        ServiceFlushRequests(isFinal: false);

        while (true)
        {
            LogRetirement? retirement;
            lock (_requestLock)
            {
                if (!_retirements.TryPeek(out retirement))
                {
                    _hasRequests = _flushRequests.Count > 0;
                    return false;
                }
            }

            if (!retirement.IsQuiescent)
            {
                return false;
            }

            // No producer uses the old generation anymore, so all its messages are in the queue by now
            if (retirement.Ticket < 0)
            {
                retirement.Ticket = _queue.EnqueuedCount;
            }

            if (_processedCount < retirement.Ticket)
            {
                return false;
            }

            if (retirement.IsFinal)
            {
                WriteDropNotice();
                ServiceFlushRequests(isFinal: true);
            }

            var success = LogMessageDispatcher.FlushAndDispose(retirement.Writers, _errors, LogDeadline.FromTimeout(_options.ShutdownTimeout));
            lock (_requestLock)
            {
                _retirements.Dequeue();
            }

            retirement.Complete(success);
            if (retirement.IsFinal)
            {
                return true;
            }

            ServiceFlushRequests(isFinal: false);
        }
    }

    private void ServiceFlushRequests(bool isFinal)
    {
        List<FlushRequest>? dueRequests = null;
        var deadline = 0L;
        lock (_requestLock)
        {
            for (var i = _flushRequests.Count - 1; i >= 0; i--)
            {
                var request = _flushRequests[i];
                if (isFinal || (_processedCount >= request.Ticket &&
                    (request.Retirement is null || request.Retirement.Wait(TimeSpan.Zero))))
                {
                    (dueRequests ??= []).Add(request);
                    deadline = Math.Max(deadline, request.Deadline);
                    _flushRequests.RemoveAt(i);
                }
            }

            _exited |= isFinal;
        }

        if (dueRequests is null)
        {
            return;
        }

        WriteDropNotice();
        _batchCount = 0;
        var result = LogMessageDispatcher.Flush(_writers, _errors, deadline) && !_abandoned;
        foreach (var request in dueRequests)
        {
            request.Result = result && (request.Retirement is null || request.Retirement.Succeeded);
            request.Completed.Set();
        }
    }

    private int GetWaitTimeout()
    {
        var timeout = long.MaxValue;
        var now = Environment.TickCount64;
        if (_batchCount > 0)
        {
            timeout = _batchStart + _flushInterval - now;
        }

        if (_hasDropToNotify)
        {
            timeout = Math.Min(timeout, _lastDropNotice + DropNoticeIntervalInMilliseconds - now);
        }

        return timeout == long.MaxValue ? Timeout.Infinite : (int)Math.Clamp(timeout, 0, int.MaxValue);
    }

    private void Wait(int timeout)
    {
        Interlocked.Exchange(ref _isWaiting, 1);
        if (!_queue.HasItem)
        {
            lock (_wakeLock)
            {
                if (!_wakeSignaled)
                {
                    Monitor.Wait(_wakeLock, timeout);
                }

                _wakeSignaled = false;
            }
        }

        Volatile.Write(ref _isWaiting, 0);
    }

    private sealed class FlushRequest(long ticket, long deadline)
    {
        public long Ticket { get; } = ticket;

        public long Deadline { get; } = deadline;

        public ManualResetEventSlim Completed { get; } = new(false);

        public bool Result { get; set; }

        public LogRetirement? Retirement { get; set; }
    }
}
