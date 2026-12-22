// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Numerics;

namespace XenoAtom.Logging;

/// <summary>
/// A counter that many threads can increment at the same time without slowing each other down.
/// </summary>
internal sealed class StripedCounter
{
    private static readonly int StripeMask = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Clamp(Environment.ProcessorCount, 1, 64)) - 1;

    private readonly PaddedLong[] _stripes = new PaddedLong[StripeMask + 1];

    public void Increment() => Interlocked.Increment(ref _stripes[Environment.CurrentManagedThreadId & StripeMask].Value);

    public long Sum()
    {
        var sum = 0L;
        foreach (ref var stripe in _stripes.AsSpan())
        {
            sum += Interlocked.Read(ref stripe.Value);
        }

        return sum;
    }
}
