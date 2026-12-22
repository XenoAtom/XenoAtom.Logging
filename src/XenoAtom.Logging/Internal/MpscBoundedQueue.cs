// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Numerics;
using System.Runtime.InteropServices;

namespace XenoAtom.Logging;

/// <summary>
/// A counter alone on its cache lines, to avoid false sharing between threads.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 128)]
internal struct PaddedLong
{
    [FieldOffset(64)]
    public long Value;
}

/// <summary>
/// A bounded lock-free queue for several producers and one consumer.
/// </summary>
internal sealed class MpscBoundedQueue<T> where T : class
{
    private readonly Slot[] _slots;
    private readonly int _mask;
    private PaddedLong _tail; // Next position to write, shared by producers
    private PaddedLong _head; // Next position to read, written only by the consumer
    private PaddedLong _cachedHead; // A past value of _head, so that producers rarely read the cache line of the consumer

    public MpscBoundedQueue(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(capacity, 1 << 30);

        Capacity = capacity;
        _slots = new Slot[(int)BitOperations.RoundUpToPowerOf2((uint)capacity)];
        _mask = _slots.Length - 1;
    }

    public int Capacity { get; }

    public int Count => (int)Math.Clamp(Volatile.Read(ref _tail.Value) - Volatile.Read(ref _head.Value), 0, int.MaxValue);

    /// <summary>
    /// Gets the number of items enqueued since the creation of this queue.
    /// </summary>
    public long EnqueuedCount => Volatile.Read(ref _tail.Value);

    /// <summary>
    /// Gets a value indicating whether the consumer can dequeue an item now.
    /// </summary>
    /// <remarks>Only for the consumer.</remarks>
    public bool HasItem
    {
        get
        {
            var head = _head.Value;
            return Volatile.Read(ref _slots[(int)head & _mask].Sequence) == head + 1;
        }
    }

    /// <summary>
    /// Determines whether fewer than <paramref name="limit"/> items are queued.
    /// </summary>
    public bool HasRoom(int limit)
    {
        var tail = Volatile.Read(ref _tail.Value);
        return tail - Volatile.Read(ref _cachedHead.Value) < limit || tail - RefreshCachedHead() < limit;
    }

    /// <summary>
    /// Tries to add an item when fewer than <paramref name="limit"/> items are queued.
    /// </summary>
    /// <param name="item">The item to add.</param>
    /// <param name="limit">The number of items the queue can hold for this call, at most <see cref="Capacity"/>.</param>
    public bool TryEnqueue(T item, int limit)
    {
        while (true)
        {
            var tail = Volatile.Read(ref _tail.Value);
            if (tail - Volatile.Read(ref _cachedHead.Value) >= limit && tail - RefreshCachedHead() >= limit)
            {
                return false;
            }

            if (Interlocked.CompareExchange(ref _tail.Value, tail + 1, tail) == tail)
            {
                // The limit guarantees that the consumer has released this slot
                ref var slot = ref _slots[(int)tail & _mask];
                slot.Item = item;
                Volatile.Write(ref slot.Sequence, tail + 1);
                return true;
            }
        }
    }

    /// <summary>
    /// Tries to remove the oldest item.
    /// </summary>
    /// <remarks>Only for the consumer.</remarks>
    public bool TryDequeue([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T? item)
    {
        var head = _head.Value;
        ref var slot = ref _slots[(int)head & _mask];
        if (Volatile.Read(ref slot.Sequence) != head + 1)
        {
            item = null;
            return false;
        }

        item = slot.Item!;
        slot.Item = null;
        Volatile.Write(ref _head.Value, head + 1);
        return true;
    }

    private long RefreshCachedHead()
    {
        var head = Volatile.Read(ref _head.Value);
        Volatile.Write(ref _cachedHead.Value, head);
        return head;
    }

    private struct Slot
    {
        // Position of the item plus one, once the item is written
        public long Sequence;
        public T? Item;
    }
}
