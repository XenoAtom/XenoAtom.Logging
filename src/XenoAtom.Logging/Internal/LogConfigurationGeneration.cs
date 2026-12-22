// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Numerics;
using System.Runtime.InteropServices;

namespace XenoAtom.Logging;

/// <summary>
/// The writers of one applied configuration, with the number of log calls using them.
/// </summary>
/// <remarks>
/// Each configuration change publishes a new generation and closes the previous one. Writers that were removed can be
/// disposed once the closed generation is quiescent, because no log call can reach them anymore.
/// </remarks>
internal sealed class LogConfigurationGeneration
{
    private static readonly int StripeMask = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Clamp(Environment.ProcessorCount, 1, 64)) - 1;

    private readonly LogMessageProcessor _processor;
    private readonly Stripe[] _stripes = new Stripe[StripeMask + 1];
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
    /// <param name="stripe">The value to pass to <see cref="Exit"/>.</param>
    /// <returns><see langword="false"/> if the generation is closed: a newer one, or none, is published.</returns>
    public bool TryEnter(out int stripe)
    {
        stripe = Environment.CurrentManagedThreadId & StripeMask;

        // The full fence of Interlocked orders the increment before the read of _closed, and Close() does the reverse:
        // either this call sees the generation closed, or IsQuiescent sees this call.
        Interlocked.Increment(ref _stripes[stripe].Count);
        if (!_closed)
        {
            return true;
        }

        Exit(stripe);
        return false;
    }

    public void Exit(int stripe)
    {
        Interlocked.Decrement(ref _stripes[stripe].Count);
        if (_closed)
        {
            _processor.ServiceRetirements();
        }
    }

    public void Close()
    {
        _closed = true;
        Interlocked.MemoryBarrier();
    }

    /// <summary>
    /// Gets a value indicating whether no log call uses this closed generation anymore.
    /// </summary>
    public bool IsQuiescent
    {
        get
        {
            foreach (ref var stripe in _stripes.AsSpan())
            {
                if (Volatile.Read(ref stripe.Count) != 0)
                {
                    return false;
                }
            }

            return true;
        }
    }

    [StructLayout(LayoutKind.Sequential, Size = 128)]
    private struct Stripe
    {
        public int Count;
    }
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

    public bool IsClaimed { get; set; }

    public bool IsQuiescent => Generation is null || Generation.IsQuiescent;

    public void Complete() => _completed.Set();

    public bool Wait(TimeSpan timeout) => _completed.Wait(timeout);
}
