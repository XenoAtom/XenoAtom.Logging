// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging.Tests;

[TestClass]
public class LogConfigurationGenerationTests
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(10);

    [TestMethod]
    public void NestedLogging_ProtectsBothGenerations()
    {
        var processor = new LogMessageSyncProcessor(new LogManagerConfig());
        var outer = new LogConfigurationGeneration(processor, []);
        var inner = new LogConfigurationGeneration(processor, []);
        var thread = LogThreadState.Current;
        Assert.IsTrue(outer.TryEnter(thread, out var outerNested));
        Assert.IsFalse(outerNested);
        try
        {
            Assert.IsTrue(inner.TryEnter(thread, out var innerNested));
            Assert.IsTrue(innerNested);
            try
            {
                outer.Close();
                inner.Close();
                Assert.IsFalse(outer.IsQuiescent);
                Assert.IsFalse(inner.IsQuiescent);
            }
            finally
            {
                inner.Exit(thread, innerNested);
            }

            Assert.IsTrue(inner.IsQuiescent);
            Assert.IsFalse(outer.IsQuiescent);
        }
        finally
        {
            outer.Exit(thread, outerNested);
        }

        Assert.IsTrue(outer.IsQuiescent);
        Assert.IsFalse(outer.TryEnter(thread, out _));
        Assert.AreEqual(0, thread.GenerationId);
    }

    [TestMethod]
    public void Close_RacingLastExit_DoesNotMissRetirement()
    {
        const int rounds = 500;
        var processor = new LogMessageSyncProcessor(new LogManagerConfig());
        LogConfigurationGeneration? generation = null;
        using var barrier = new Barrier(2);
        var logging = Task.Run(() =>
        {
            var thread = LogThreadState.Current;
            for (var i = 0; i < rounds; i++)
            {
                Assert.IsTrue(barrier.SignalAndWait(TestTimeout));
                var current = generation!;
                Assert.IsTrue(current.TryEnter(thread, out var nested));
                try
                {
                    Assert.IsTrue(barrier.SignalAndWait(TestTimeout));
                }
                finally
                {
                    current.Exit(thread, nested);
                }
            }
        });

        for (var i = 0; i < rounds; i++)
        {
            generation = new LogConfigurationGeneration(processor, []);
            var retirement = new LogRetirement(generation, [], isFinal: false);
            Assert.IsTrue(barrier.SignalAndWait(TestTimeout));
            Assert.IsTrue(barrier.SignalAndWait(TestTimeout));
            generation.Close();
            processor.Retire(retirement);
            processor.ServiceRetirements();
            Assert.IsTrue(retirement.Wait(TestTimeout), $"Retirement {i} missed the last exit.");
        }

        Assert.IsTrue(logging.Wait(TestTimeout));
        var finalRetirement = new LogRetirement(null, [], isFinal: true);
        processor.Retire(finalRetirement);
        processor.ServiceRetirements();
        Assert.IsTrue(finalRetirement.Wait(TestTimeout));
    }
}
