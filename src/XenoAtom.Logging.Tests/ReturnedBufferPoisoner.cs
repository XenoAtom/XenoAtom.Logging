// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;

namespace XenoAtom.Logging.Tests;

// ArrayPool publishes this event synchronously after a return. Reuse that buffer immediately, rather than relying on a race.
internal sealed class ReturnedBufferPoisoner<T>(int length, T fill) : EventListener
{
    private readonly int _threadId = Environment.CurrentManagedThreadId;

    public bool Poisoned { get; private set; }

    protected override void OnEventSourceCreated(EventSource eventSource)
    {
        if (eventSource.Name == "System.Buffers.ArrayPoolEventSource")
        {
            EnableEvents(eventSource, EventLevel.Verbose);
        }
    }

    protected override void OnEventWritten(EventWrittenEventArgs eventData)
    {
        if (Poisoned || Environment.CurrentManagedThreadId != _threadId || eventData.EventName != "BufferReturned" ||
            eventData.Payload is not { Count: >= 3 } payload || payload[1] is not int size || size != length ||
            payload[2] is not int poolId || poolId != RuntimeHelpers.GetHashCode(ArrayPool<T>.Shared))
        {
            return;
        }

        Poisoned = true;
        var buffer = ArrayPool<T>.Shared.Rent(length);
        buffer.AsSpan().Fill(fill);
        ArrayPool<T>.Shared.Return(buffer);
    }
}
