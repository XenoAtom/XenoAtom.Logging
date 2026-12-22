// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging.Tests;

[TestClass]
public class LogMessageInternalPoolTests
{
    [TestMethod]
    public void Rent_WhenEmpty_CreatesMessage()
    {
        var pool = new LogMessageInternalPool(2);
        var first = pool.Rent();
        var second = pool.Rent();
        Assert.AreNotSame(first, second);

        pool.Return(first);
        Assert.AreSame(first, pool.Rent());
    }

    [TestMethod]
    public void Return_WhenFull_IgnoresMessage()
    {
        var pool = new LogMessageInternalPool(2);
        var messages = Enumerable.Range(0, 5).Select(_ => pool.Rent()).ToArray();
        foreach (var message in messages)
        {
            pool.Return(message);
        }

        var rented = Enumerable.Range(0, 5).Select(_ => pool.Rent()).ToArray();
        Assert.AreEqual(5, rented.Distinct().Count());
    }

    [TestMethod]
    public void ConcurrentRentAndReturn_NeverShareAMessage()
    {
        // A message rented twice at the same time is seen by the exchange of its nesting depth, used here as an owner flag
        var pool = new LogMessageInternalPool(8);
        var shared = 0;
        var stop = false;
        var threads = Enumerable.Range(0, Math.Clamp(Environment.ProcessorCount, 2, 16)).Select(_ => new Thread(() =>
        {
            while (!Volatile.Read(ref stop))
            {
                var message = pool.Rent();
                if (Interlocked.Exchange(ref message.NestingDepth, 1) != 0)
                {
                    Interlocked.Increment(ref shared);
                }

                pool.Return(message);
            }
        })).ToArray();

        foreach (var thread in threads) thread.Start();
        Thread.Sleep(1000);
        Volatile.Write(ref stop, true);
        foreach (var thread in threads) thread.Join();

        Assert.AreEqual(0, shared);
    }
}
