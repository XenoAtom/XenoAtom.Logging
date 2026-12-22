// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Numerics;

namespace XenoAtom.Logging;

/// <summary>
/// A bounded lock-free cache of messages, safe for any number of threads.
/// </summary>
/// <remarks>
/// The pool starts empty and never limits the number of messages: an empty pool creates a message and a full one leaves
/// the returned message to the GC. A message that is never returned, for example because a value of an interpolated string
/// threw, is therefore not a leak. Slots carry a position that never repeats, which rules out ABA races.
/// </remarks>
internal sealed class LogMessageInternalPool
{
    private readonly Slot[] _slots;
    private readonly int _mask;
    private readonly int _maxRetainedTextLength;
    private PaddedLong _head;
    private PaddedLong _tail;

    public LogMessageInternalPool(int capacity, int maxRetainedTextLength = 4096)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(capacity, 1 << 30);

        _maxRetainedTextLength = maxRetainedTextLength;
        _slots = new Slot[(int)BitOperations.RoundUpToPowerOf2((uint)Math.Max(capacity, 2))];
        _mask = _slots.Length - 1;
        for (var i = 0; i < _slots.Length; i++)
        {
            _slots[i].Sequence = i;
        }
    }

    public LogMessageInternal Rent()
    {
        while (true)
        {
            var head = Volatile.Read(ref _head.Value);
            ref var slot = ref _slots[(int)head & _mask];
            var difference = Volatile.Read(ref slot.Sequence) - (head + 1);
            if (difference == 0)
            {
                if (Interlocked.CompareExchange(ref _head.Value, head + 1, head) == head)
                {
                    var message = slot.Message!;
                    slot.Message = null;
                    Volatile.Write(ref slot.Sequence, head + _slots.Length);
                    return message;
                }
            }
            else if (difference < 0)
            {
                return new LogMessageInternal();
            }
        }
    }

    /// <summary>
    /// Resets a message and gives it back. The caller must not use it anymore.
    /// </summary>
    public void Return(LogMessageInternal message)
    {
        message.Reset();
        message.TrimRetainedTextBuffer(_maxRetainedTextLength);

        while (true)
        {
            var tail = Volatile.Read(ref _tail.Value);
            ref var slot = ref _slots[(int)tail & _mask];
            var difference = Volatile.Read(ref slot.Sequence) - tail;
            if (difference == 0)
            {
                if (Interlocked.CompareExchange(ref _tail.Value, tail + 1, tail) == tail)
                {
                    slot.Message = message;
                    Volatile.Write(ref slot.Sequence, tail + 1);
                    return;
                }
            }
            else if (difference < 0)
            {
                message.TrimRetainedTextBuffer(0);
                return;
            }
        }
    }

    private struct Slot
    {
        public long Sequence;
        public LogMessageInternal? Message;
    }
}
