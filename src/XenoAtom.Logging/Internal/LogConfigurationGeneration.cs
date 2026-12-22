// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// The writers of one applied configuration, which also knows whether a log call uses them.
/// </summary>
/// <remarks>
/// Each configuration change publishes a new generation and closes the previous one. Writers that were removed can be
/// disposed once the closed generation is quiescent, because no log call can reach them anymore. Log calls are frequent and
/// configuration changes are not, so a log call only writes to the state of its own thread, and Close() pays for the
/// synchronization.
/// </remarks>
internal sealed class LogConfigurationGeneration
{
    private static int _lastId;

    private readonly LogMessageProcessor _processor;
    private readonly int _id = Interlocked.Increment(ref _lastId);
    private int _nestedUseCount;
    private volatile bool _closed;

    public LogConfigurationGeneration(LogMessageProcessor processor, LogWriter[] writers)
    {
        _processor = processor;
        Writers = writers;
    }

    /// <summary>
    /// Gets all the writers of this configuration, once each.
    /// </summary>
    public LogWriter[] Writers { get; }

    /// <summary>
    /// Starts to use this generation.
    /// </summary>
    /// <param name="thread">The state of the current thread.</param>
    /// <param name="isNested">The value to pass to <see cref="Exit"/>.</param>
    /// <returns><see langword="false"/> if the generation is closed: a newer one, or none, is published.</returns>
    public bool TryEnter(LogThreadState thread, out bool isNested)
    {
        // A writer that logs already uses a generation, possibly another one
        isNested = thread.GenerationId != 0;
        if (isNested)
        {
            Interlocked.Increment(ref _nestedUseCount);
        }
        else
        {
            thread.GenerationId = _id;
        }

        // The process-wide barrier of Close() orders the write above before this read without a fence here: either this call
        // sees the generation closed, or IsQuiescent sees this call. The same applies to Exit().
        if (!_closed)
        {
            return true;
        }

        Exit(thread, isNested);
        return false;
    }

    public void Exit(LogThreadState thread, bool isNested)
    {
        if (isNested)
        {
            Interlocked.Decrement(ref _nestedUseCount);
        }
        else
        {
            thread.GenerationId = 0;
        }

        if (_closed)
        {
            _processor.ServiceRetirements();
        }
    }

    public void Close()
    {
        _closed = true;
        Interlocked.MemoryBarrierProcessWide();
    }

    /// <summary>
    /// Gets a value indicating whether no log call uses this closed generation anymore.
    /// </summary>
    public bool IsQuiescent => Volatile.Read(ref _nestedUseCount) == 0 && !LogThreadState.IsGenerationInUse(_id);
}

/// <summary>
/// A request to flush and dispose writers once the generation that used them is quiescent.
/// </summary>
internal sealed class LogRetirement
{
    private readonly ManualResetEventSlim _completed = new(false);

    public LogRetirement(LogConfigurationGeneration? generation, LogWriter[] writers, bool isFinal)
    {
        Generation = generation;
        Writers = writers;
        IsFinal = isFinal;
    }

    public LogConfigurationGeneration? Generation { get; }

    public LogWriter[] Writers { get; }

    /// <summary>
    /// Gets a value indicating whether nothing is logged after this retirement.
    /// </summary>
    public bool IsFinal { get; }

    /// <summary>
    /// Gets or sets the number of messages to process before this retirement, once the generation is quiescent.
    /// </summary>
    public long Ticket { get; set; } = -1;

    public bool Succeeded { get; private set; }

    public bool IsQuiescent => Generation is null || Generation.IsQuiescent;

    public void Complete(bool succeeded)
    {
        Succeeded = succeeded;
        _completed.Set();
    }

    public bool Wait(TimeSpan timeout) => _completed.Wait(timeout);
}
