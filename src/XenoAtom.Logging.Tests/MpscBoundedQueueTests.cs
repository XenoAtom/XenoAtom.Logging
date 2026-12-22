// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging.Tests;

[TestClass]
public class MpscBoundedQueueTests
{
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(100)]
    public void Queue_RespectsCapacityAndOrder(int capacity)
    {
        var queue = new MpscBoundedQueue<object>(capacity);
        for (var round = 0; round < 5; round++)
        {
            for (var i = 0; i < capacity; i++)
            {
                Assert.IsTrue(queue.HasRoom(capacity));
                Assert.IsTrue(queue.TryEnqueue(i, capacity));
            }

            Assert.IsFalse(queue.HasRoom(capacity));
            Assert.IsFalse(queue.TryEnqueue(-1, capacity));
            Assert.AreEqual(capacity, queue.Count);

            for (var i = 0; i < capacity; i++)
            {
                Assert.IsTrue(queue.HasItem);
                Assert.IsTrue(queue.TryDequeue(out var item));
                Assert.AreEqual(i, item);
            }

            Assert.IsFalse(queue.HasItem);
            Assert.IsFalse(queue.TryDequeue(out _));
        }

        Assert.AreEqual(capacity * 5L, queue.EnqueuedCount);
    }

    [TestMethod]
    public void Queue_WithLowerLimit_KeepsRoom()
    {
        var queue = new MpscBoundedQueue<object>(8);
        for (var i = 0; i < 7; i++)
        {
            Assert.IsTrue(queue.TryEnqueue(i, 7));
        }

        Assert.IsFalse(queue.TryEnqueue("low", 7));
        Assert.IsTrue(queue.TryEnqueue("high", 8));
    }

    [TestMethod]
    public void Queue_WithConcurrentProducers_KeepsOrderPerProducer()
    {
        const int producerCount = 8;
        const int messageCount = 50_000;
        var queue = new MpscBoundedQueue<Tuple<int, int>>(37);
        var producers = Enumerable.Range(0, producerCount).Select(producer => new Thread(() =>
        {
            for (var i = 0; i < messageCount; i++)
            {
                var item = Tuple.Create(producer, i);
                while (!queue.TryEnqueue(item, 37)) Thread.Yield();
            }
        })).ToArray();
        foreach (var producer in producers) producer.Start();

        var next = new int[producerCount];
        for (var received = 0; received < producerCount * messageCount;)
        {
            if (queue.TryDequeue(out var item))
            {
                Assert.AreEqual(next[item.Item1]++, item.Item2);
                received++;
            }
            else
            {
                Thread.Yield();
            }
        }

        foreach (var producer in producers) producer.Join();
        Assert.IsFalse(queue.HasItem);
    }
}
