// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Reflection;

namespace XenoAtom.Logging.Tests;

[TestClass]
public class LogMessageQueueWorkerTests
{
    [TestMethod]
    public void RecursiveDrop_WithIdleWorker_WakesForNotice()
    {
        var timeout = TimeSpan.FromSeconds(10);
        using var noticed = new ManualResetEventSlim();
        var writer = new NoticeWriter(noticed);
        var worker = new LogMessageQueueWorker(new LogMessageQueueOptions(
            "Tests.DropNoticeWake", 4, 4, TimeSpan.FromSeconds(1), true,
            LogLevel.Fatal, timeout), new LogErrorReporter(static () => null), static (message, _) => message.NestingDepth = 0);
        worker.SetWriters([writer], [writer]);
        worker.Start();
        try
        {
            // Observe the actual sleep handshake instead of relying on a delay to make the race reproducible.
            var waiting = typeof(LogMessageQueueWorker).GetField("_isWaiting", BindingFlags.Instance | BindingFlags.NonPublic)!;
            Assert.IsTrue(SpinWait.SpinUntil(() => (int)waiting.GetValue(worker)! != 0, timeout));
            Assert.IsFalse(worker.TryRent(LogThreadState.MaxNestingDepth, LogLevel.Info, LoggerOverflowMode.DropAndNotify, out _));
            Assert.IsTrue(noticed.Wait(TimeSpan.FromSeconds(2)), "The idle worker missed a drop-only notification.");
        }
        finally
        {
            var retirement = new LogRetirement(null, [writer], isFinal: true);
            worker.Retire(retirement);
            Assert.IsTrue(worker.Shutdown(retirement, timeout).IsComplete);
        }
    }

    private sealed class NoticeWriter(ManualResetEventSlim noticed) : LogWriter
    {
        protected override void Log(LogMessage logMessage) => noticed.Set();
    }
}
