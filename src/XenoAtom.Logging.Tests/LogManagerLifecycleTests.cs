// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Collections.Concurrent;
using System.Diagnostics;

namespace XenoAtom.Logging.Tests;

/// <summary>
/// Tests that logging neither throws, blocks nor loses messages when writers fail, change, or are slow.
/// </summary>
[TestClass]
public class LogManagerLifecycleTests
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(10);

    [TestInitialize]
    public void Initialize() => LogManager.Shutdown();

    [TestCleanup]
    public void Cleanup() => LogManager.Shutdown(TimeSpan.Zero);

    [TestMethod]
    public void Log_BeforeInitialize_DoesNothing()
    {
        var logger = LogManager.GetLogger("Tests.Lifecycle.Before");
        Assert.IsFalse(logger.IsEnabled(LogLevel.Fatal));
        logger.Info("ignored");
        logger.Fatal($"ignored {1}");
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Log_DuringConcurrentShutdown_NeverThrows(bool isAsync)
    {
        var logger = LogManager.GetLogger("Tests.Lifecycle.Concurrent");
        var stop = false;
        Exception? failure = null;
        var threads = Enumerable.Range(0, 4).Select(_ => new Thread(() =>
        {
            try
            {
                while (!Volatile.Read(ref stop)) logger.Info($"message {1}");
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        })).ToArray();
        foreach (var thread in threads) thread.Start();

        for (var i = 0; i < 50; i++)
        {
            var writer = new TestWriter();
            Start(CreateConfig(writer), isAsync);
            Thread.Sleep(1);
            Assert.IsTrue(LogManager.Shutdown().IsComplete);
            Assert.AreEqual(0, writer.CallsAfterDispose, "A writer was used after its disposal.");
            Assert.AreEqual(1, writer.DisposeCount);
        }

        Volatile.Write(ref stop, true);
        foreach (var thread in threads) thread.Join();
        Assert.IsNull(failure);
    }

    [TestMethod]
    public void GetLogger_DuringConcurrentInitialize_IsAlwaysConfigured()
    {
        for (var i = 0; i < 200; i++)
        {
            var loggers = new ConcurrentBag<Logger>();
            using var barrier = new Barrier(3);
            var tasks = Enumerable.Range(0, 2).Select(t => Task.Run(() =>
            {
                barrier.SignalAndWait();
                for (var j = 0; j < 10; j++) loggers.Add(LogManager.GetLogger($"Tests.Lifecycle.Race.{i}.{t}.{j}"));
            })).ToArray();
            barrier.SignalAndWait();
            LogManager.Initialize(CreateConfig(new TestWriter()));
            Task.WaitAll(tasks);

            Assert.IsTrue(loggers.All(x => x.IsEnabled(LogLevel.Info)), "A logger missed the configuration.");
            LogManager.Shutdown();
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ApplyChanges_AddedWriterIsFlushed_AndRemovedWriterIsDisposed(bool isAsync)
    {
        var first = new TestWriter();
        var added = new TestWriter();
        var config = CreateConfig(first);
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Apply");
        logger.Info("one");

        var addedConfig = new LogWriterConfig(added);
        config.RootLogger.Writers.Add(addedConfig);
        config.ApplyChanges();
        logger.Info("two");
        Assert.IsTrue(LogManager.Flush(TestTimeout));
        Assert.IsTrue(added.FlushCount > 0);

        config.RootLogger.Writers.Remove(addedConfig);
        config.ApplyChanges();
        Assert.AreEqual(1, added.DisposeCount, "ApplyChanges must return once the removed writer is disposed.");
        logger.Info("three");
        LogManager.Shutdown();

        CollectionAssert.AreEqual(new[] { "one", "two", "three" }, first.Messages.ToArray());
        CollectionAssert.AreEqual(new[] { "two" }, added.Messages.ToArray());
        Assert.AreEqual(1, added.DisposeCount);
        Assert.AreEqual(1, first.DisposeCount);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ApplyChanges_UnderLoad_DeliversEveryMessageAndDisposesInOrder(bool isAsync)
    {
        var permanent = new TestWriter { KeepsMessages = false };
        var config = CreateConfig(permanent);
        config.OverflowMode = LoggerOverflowMode.Block;
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.ApplyLoad");
        var stop = false;
        var logged = 0L;
        var threads = Enumerable.Range(0, 4).Select(_ => new Thread(() =>
        {
            while (!Volatile.Read(ref stop))
            {
                logger.Info($"message {1}");
                Interlocked.Increment(ref logged);
            }
        })).ToArray();
        foreach (var thread in threads) thread.Start();

        for (var i = 0; i < 50; i++)
        {
            var temporary = new TestWriter { KeepsMessages = false };
            var writerConfig = new LogWriterConfig(temporary);
            config.RootLogger.Writers.Add(writerConfig);
            config.ApplyChanges();
            Thread.Sleep(1);
            config.RootLogger.Writers.Remove(writerConfig);
            config.ApplyChanges();
            Assert.AreEqual(1, temporary.DisposeCount);
            Assert.AreEqual(0, temporary.CallsAfterDispose);
        }

        Volatile.Write(ref stop, true);
        foreach (var thread in threads) thread.Join();
        Assert.IsTrue(LogManager.Shutdown(TestTimeout).IsComplete);
        Assert.AreEqual(logged, permanent.Count);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ApplyChanges_FromAWriter_RemovesItWithoutDeadlock(bool isAsync)
    {
        var other = new TestWriter();
        var config = CreateConfig(other);
        var failing = new TestWriter();
        var failingConfig = new LogWriterConfig(failing);
        failing.OnLog = () =>
        {
            config.RootLogger.Writers.Remove(failingConfig);
            config.ApplyChanges();
            Assert.AreEqual(0, failing.DisposeCount, "A writer must not be disposed while it runs.");
        };
        config.RootLogger.Writers.Add(failingConfig);
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.SelfRemoval");

        logger.Info("one");
        Assert.IsTrue(LogManager.Flush(TestTimeout));
        logger.Info("two");
        Assert.IsTrue(LogManager.Flush(TestTimeout));

        Assert.AreEqual(1, failing.DisposeCount);
        Assert.AreEqual(1, failing.Count);
        Assert.AreEqual(2, other.Count);
        Assert.AreEqual(0, failing.ErrorCount);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Shutdown_FromAWriter_ClosesWriters(bool isAsync)
    {
        var writer = new TestWriter { OnLog = () => LogManager.Shutdown() };
        Start(CreateConfig(writer), isAsync);
        LogManager.GetLogger("Tests.Lifecycle.SelfShutdown").Info("last");
        WaitUntil(() => writer.DisposeCount == 1);
        Assert.IsFalse(LogManager.IsInitialized);
        Assert.AreEqual(0, writer.CallsAfterDispose);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Flush_WritesMessagesAlreadyLogged(bool isAsync)
    {
        var writer = new TestWriter();
        var config = CreateConfig(writer);
        config.AsyncFlushOnIdle = false;
        config.AsyncFlushInterval = TimeSpan.FromHours(1);
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Flush");
        for (var i = 0; i < 100; i++) logger.Info($"message {i}");
        Assert.AreEqual(0, writer.FlushCount);

        Assert.IsTrue(LogManager.Flush(TestTimeout));
        Assert.AreEqual(100, writer.Count);
        Assert.AreEqual(1, writer.FlushCount);
        Assert.IsTrue(LogManager.IsInitialized);
    }

    [TestMethod]
    public void Flush_WithStuckWriter_ReturnsAfterTimeout()
    {
        using var gate = new ManualResetEventSlim();
        var writer = new TestWriter { OnLog = () => gate.Wait(TestTimeout) };
        LogManager.InitializeForAsync(CreateConfig(writer));
        LogManager.GetLogger("Tests.Lifecycle.FlushStuck").Info("stuck");

        Assert.IsFalse(LogManager.Flush(TimeSpan.FromMilliseconds(50)));
        gate.Set();
        Assert.IsTrue(LogManager.Flush(TestTimeout));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Flush_FromAWriter_ReturnsFalse(bool isAsync)
    {
        bool? result = null;
        var writer = new TestWriter { OnLog = () => result ??= LogManager.Flush(TestTimeout) };
        Start(CreateConfig(writer), isAsync);
        LogManager.GetLogger("Tests.Lifecycle.FlushNested").Info("nested");
        LogManager.Shutdown();
        Assert.AreEqual(false, result);
    }

    [TestMethod]
    public void AsyncMode_FlushesWhileTheQueueIsNeverEmpty()
    {
        var writer = new TestWriter { KeepsMessages = false };
        var config = CreateConfig(writer);
        config.AsyncBatchSize = 100;
        config.AsyncFlushInterval = TimeSpan.FromHours(1);
        config.OverflowMode = LoggerOverflowMode.Block;
        // Each written message queues work, so that the queue is not empty before the end
        LogManager.InitializeForAsync(config);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Load");
        using var gate = new ManualResetEventSlim();
        writer.OnLog = () => gate.Wait(TestTimeout);
        for (var i = 0; i < 1000; i++) logger.Info($"message {i}");
        var flushCountBefore = writer.FlushCount;
        var countsAtFlush = writer.CountsAtFlush;
        gate.Set();
        Assert.IsTrue(LogManager.Flush(TestTimeout));

        Assert.AreEqual(0, flushCountBefore);
        CollectionAssert.IsSubsetOf(new[] { 100, 200, 500, 900 }, countsAtFlush.ToArray());
    }

    [TestMethod]
    public void AsyncMode_FlushInterval_IsRespectedWithoutFlushOnIdle()
    {
        var writer = new TestWriter();
        var config = CreateConfig(writer);
        config.AsyncFlushOnIdle = false;
        config.AsyncFlushInterval = TimeSpan.FromMilliseconds(100);
        LogManager.InitializeForAsync(config);
        LogManager.GetLogger("Tests.Lifecycle.Interval").Info("message");

        WaitUntil(() => writer.Count == 1);
        WaitUntil(() => writer.FlushCount == 1);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void FlushLevel_FlushesAfterTheMessage(bool isAsync)
    {
        var writer = new TestWriter();
        var config = CreateConfig(writer);
        config.FlushLevel = LogLevel.Error;
        config.AsyncFlushOnIdle = false;
        config.AsyncFlushInterval = TimeSpan.FromHours(1);
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.FlushLevel");

        logger.Info("info");
        logger.Error("error");
        WaitUntil(() => writer.FlushCount == 1);
        CollectionAssert.AreEqual(new[] { 2 }, writer.CountsAtFlush.ToArray());
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void FailingWriter_DoesNotAffectOtherWritersNorTheCaller(bool isAsync)
    {
        var failing = new TestWriter { OnLog = static () => throw new IOException("disk full") };
        var console = new TestWriter();
        var errors = new ConcurrentQueue<LogError>();
        var config = CreateConfig(failing, console);
        config.ErrorHandler = errors.Enqueue;
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Failing");
        for (var i = 0; i < 100; i++) logger.Info($"message {i}");
        Assert.IsTrue(LogManager.Flush(TestTimeout));

        Assert.AreEqual(100, console.Count);
        Assert.AreEqual(100, failing.ErrorCount);
        Assert.AreEqual(0, console.ErrorCount);
        Assert.AreEqual(100, errors.Count);
        Assert.IsTrue(errors.All(x => x.Writer == failing && x.Kind == LogErrorKind.Write && x.Exception is IOException));
        var diagnostics = LogManager.GetDiagnostics();
        Assert.AreEqual(100, diagnostics.ErrorCount);
        Assert.AreEqual(0, diagnostics.DroppedMessages);
    }

    [TestMethod]
    public void FailingWriter_WithThrowOnWriterError_ThrowsAfterAllWriters()
    {
        var failing = new TestWriter { OnLog = static () => throw new IOException("disk full") };
        var console = new TestWriter();
        var config = CreateConfig(failing, console);
        config.ThrowOnWriterError = true;
        LogManager.Initialize(config);

        Assert.Throws<IOException>(() => LogManager.GetLogger("Tests.Lifecycle.Throw").Info("message"));
        Assert.AreEqual(1, console.Count);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ErrorHandlerThatLogs_DoesNotCallItself(bool isAsync)
    {
        var calls = 0;
        var config = CreateConfig(new TestWriter { OnLog = static () => throw new IOException("disk full") });
        config.ErrorHandler = _ =>
        {
            Interlocked.Increment(ref calls);
            LogManager.GetLogger("Tests.Lifecycle.Handler").Error("a writer failed");
        };
        Start(config, isAsync);
        LogManager.GetLogger("Tests.Lifecycle.HandlerLogs").Info("message");
        Assert.IsTrue(LogManager.Shutdown(TestTimeout).IsComplete);
        Assert.IsTrue(calls is 1 or 2, $"Unexpected calls: {calls}");
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WriterThatLogs_NeitherDeadlocksNorFeedsItself(bool isAsync)
    {
        var writer = new TestWriter { OnLog = static () => LogManager.GetLogger("Tests.Lifecycle.Nested").Info("nested") };
        var config = CreateConfig(writer);
        config.OverflowMode = LoggerOverflowMode.Block;
        config.AsyncLogMessageQueueCapacity = 1;
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Outer");

        var log = Task.Run(() =>
        {
            for (var i = 0; i < 100; i++) logger.Info($"outer {i}");
        });
        Assert.IsTrue(log.Wait(TestTimeout), "Logging is blocked.");
        Assert.IsTrue(LogManager.Flush(TestTimeout));

        Assert.AreEqual(100, writer.Messages.Count(static x => x.StartsWith("outer", StringComparison.Ordinal)));
        Assert.IsTrue(LogManager.GetDiagnostics().DroppedMessages > 0);
    }

    [TestMethod]
    public void BlockMode_WaitsWithoutUsingTheCpu()
    {
        using var gate = new ManualResetEventSlim();
        var config = CreateConfig(new TestWriter { OnLog = () => gate.Wait(TestTimeout) });
        config.OverflowMode = LoggerOverflowMode.Block;
        config.AsyncLogMessageQueueCapacity = 1;
        LogManager.InitializeForAsync(config);
        var logger = LogManager.GetLogger("Tests.Lifecycle.BlockCpu");
        var threads = Enumerable.Range(0, 4).Select(_ => new Thread(() =>
        {
            for (var i = 0; i < 2; i++) logger.Info("message");
        })).ToArray();
        foreach (var thread in threads) thread.Start();
        Thread.Sleep(100);

        using var process = Process.GetCurrentProcess();
        var before = process.TotalProcessorTime;
        Thread.Sleep(500);
        process.Refresh();
        var used = process.TotalProcessorTime - before;
        gate.Set();
        foreach (var thread in threads) Assert.IsTrue(thread.Join(TestTimeout));

        Assert.IsTrue(used < TimeSpan.FromMilliseconds(400), $"Blocked threads used {used.TotalMilliseconds} ms of CPU in 500 ms.");
    }

    [TestMethod]
    public void Shutdown_WithSlowWriter_WaitsAsLongAsAsked()
    {
        var writer = new TestWriter { OnLog = static () => Thread.Sleep(1) };
        LogManager.InitializeForAsync(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.Lifecycle.Slow");
        for (var i = 0; i < 100; i++) logger.Info("message");

        var result = LogManager.Shutdown(Timeout.InfiniteTimeSpan);
        Assert.IsTrue(result.IsComplete);
        Assert.AreEqual(100, writer.Count);
        Assert.AreEqual(1, writer.DisposeCount);
    }

    [TestMethod]
    public void Shutdown_AfterTimeout_ReportsLostMessagesAndClosesWriters()
    {
        var errors = new ConcurrentQueue<LogError>();
        var writer = new TestWriter { OnLog = static () => Thread.Sleep(20) };
        var config = CreateConfig(writer);
        config.ErrorHandler = errors.Enqueue;
        LogManager.InitializeForAsync(config);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Lost");
        for (var i = 0; i < 1000; i++) logger.Info("message");

        var result = LogManager.Shutdown(TimeSpan.FromMilliseconds(100));
        Assert.IsTrue(result.WritersClosed);
        Assert.IsFalse(result.IsComplete);
        Assert.AreEqual(1000, result.LostMessages + writer.Count);
        Assert.AreEqual(1, writer.DisposeCount);
        Assert.AreEqual(0, writer.CallsAfterDispose);
        Assert.IsTrue(errors.Any(static x => x.Kind == LogErrorKind.Shutdown));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Shutdown_WithStuckWriter_DoesNotDisposeItWhileItRuns(bool isAsync)
    {
        using var gate = new ManualResetEventSlim();
        using var entered = new ManualResetEventSlim();
        var writer = new TestWriter
        {
            OnLog = () =>
            {
                entered.Set();
                gate.Wait(TestTimeout);
            }
        };
        Start(CreateConfig(writer), isAsync);
        var log = Task.Run(() => LogManager.GetLogger("Tests.Lifecycle.Stuck").Info("message"));
        Assert.IsTrue(entered.Wait(TestTimeout));

        var result = LogManager.Shutdown(TimeSpan.FromMilliseconds(50));
        Assert.IsFalse(result.WritersClosed);
        Assert.AreEqual(0, writer.DisposeCount);

        gate.Set();
        WaitUntil(() => writer.DisposeCount == 1);
        Assert.IsTrue(log.Wait(TestTimeout));
        Assert.AreEqual(0, writer.CallsAfterDispose);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ValueThatThrows_DoesNotBreakLaterMessages(bool isAsync)
    {
        var writer = new TestWriter();
        var config = CreateConfig(writer);
        config.AsyncLogMessageQueueCapacity = 4;
        config.OverflowMode = LoggerOverflowMode.Block;
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.ValueThrows");
        for (var i = 0; i < 20; i++)
        {
            Assert.Throws<InvalidOperationException>(() => logger.Info($"value {Fail()}"));
        }

        var log = Task.Run(() => logger.Info("after"));
        Assert.IsTrue(log.Wait(TestTimeout), "The messages that failed were not released.");
        Assert.IsTrue(LogManager.Shutdown(TestTimeout).IsComplete);
        CollectionAssert.AreEqual(new[] { "after" }, writer.Messages.ToArray());

        static int Fail() => throw new InvalidOperationException();
    }

    [TestMethod]
    public void InvalidFormat_IsWrittenInsteadOfThrown()
    {
        var writer = new TestWriter();
        LogManager.Initialize(CreateConfig(writer));
        LogManager.GetLogger("Tests.Lifecycle.Format").Info($"value {42,0:Q}, {7,4}, {7,-4}|");
        CollectionAssert.AreEqual(new[] { "value <format error: FormatException>,    7, 7   |" }, writer.Messages.ToArray());
    }

    [TestMethod]
    public void DropAndNotify_WritesTheNumberOfDroppedMessages()
    {
        using var gate = new ManualResetEventSlim();
        var writer = new TestWriter { OnLog = () => gate.Wait(TestTimeout) };
        var config = CreateConfig(writer);
        config.AsyncLogMessageQueueCapacity = 8;
        LogManager.InitializeForAsync(config);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Notify");
        for (var i = 0; i < 100; i++) logger.Info($"message {i}");
        var dropped = LogManager.GetDiagnostics().DroppedMessages;
        gate.Set();
        Assert.IsTrue(LogManager.Flush(TestTimeout));

        Assert.IsTrue(dropped > 0);
        Assert.AreEqual(100 - dropped, writer.Messages.Count(static x => x.StartsWith("message", StringComparison.Ordinal)));
        Assert.AreEqual(1, writer.Messages.Count(x => x == $"{dropped} log messages were dropped because the logging queue was full"));
    }

    [TestMethod]
    public void FullQueue_KeepsRoomForWarningsAndErrors()
    {
        using var gate = new ManualResetEventSlim();
        var writer = new TestWriter { OnLog = () => gate.Wait(TestTimeout) };
        var config = CreateConfig(writer);
        config.AsyncLogMessageQueueCapacity = 16;
        config.OverflowMode = LoggerOverflowMode.Drop;
        LogManager.InitializeForAsync(config);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Priority");
        for (var i = 0; i < 100; i++) logger.Info($"message {i}");
        logger.Error("important");
        gate.Set();
        LogManager.Shutdown();

        CollectionAssert.Contains(writer.Messages.ToArray(), "important");
    }

    [TestMethod]
    public void DroppedMessages_LeaveAGapInSequenceIds()
    {
        using var gate = new ManualResetEventSlim();
        var writer = new TestWriter { OnLog = () => gate.Wait(TestTimeout) };
        var config = CreateConfig(writer);
        config.AsyncLogMessageQueueCapacity = 4;
        config.OverflowMode = LoggerOverflowMode.Drop;
        LogManager.InitializeForAsync(config);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Gap");
        for (var i = 0; i < 50; i++) logger.Info("message");
        gate.Set();
        Assert.IsTrue(LogManager.Flush(TestTimeout));
        logger.Info("last");
        LogManager.Shutdown();

        var ids = writer.SequenceIds.ToArray();
        Assert.AreEqual(1, ids[0]);
        Assert.AreEqual(51, ids[^1]);
        Assert.IsTrue(ids.Length < 51);
    }

    [TestMethod]
    public void LoggerWithoutWriterAtALevel_IsDisabledAtThisLevel()
    {
        var config = new LogManagerConfig { RootLogger = { MinimumLevel = LogLevel.Trace } };
        config.RootLogger.Writers.Add(new TestWriter(), LogLevel.Warn);
        config.Loggers.Add("Tests.Silent", [], includeParents: false);
        LogManager.Initialize(config);

        var logger = LogManager.GetLogger("Tests.Lifecycle.Effective");
        Assert.IsFalse(logger.IsEnabled(LogLevel.Info));
        Assert.IsTrue(logger.IsEnabled(LogLevel.Warn));
        Assert.IsFalse(logger.IsEnabled(LogLevel.None));
        Assert.IsFalse(LogManager.GetLogger("Tests.Silent").IsEnabled(LogLevel.Fatal));
    }

    [TestMethod]
    public void Initialize_WithNullConfig_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => LogManager.Initialize(null!));
        Assert.Throws<ArgumentNullException>(() => LogManager.InitializeForAsync(null!));
    }

    private static void Start(LogManagerConfig config, bool isAsync)
    {
        if (isAsync)
        {
            LogManager.InitializeForAsync(config);
        }
        else
        {
            LogManager.Initialize(config);
        }
    }

    private static LogManagerConfig CreateConfig(params LogWriter[] writers)
    {
        var config = new LogManagerConfig { RootLogger = { MinimumLevel = LogLevel.Trace } };
        foreach (var writer in writers)
        {
            config.RootLogger.Writers.Add(writer);
        }

        return config;
    }

    private static void WaitUntil(Func<bool> condition)
        => Assert.IsTrue(SpinWait.SpinUntil(condition, TestTimeout), "Timed out waiting for a condition.");

    private sealed class TestWriter : LogWriter
    {
        private int _count;
        private int _flushCount;
        private int _disposeCount;
        private int _callsAfterDispose;

        public ConcurrentQueue<string> Messages { get; } = new();

        public ConcurrentQueue<long> SequenceIds { get; } = new();

        public ConcurrentQueue<int> CountsAtFlush { get; } = new();

        public bool KeepsMessages { get; init; } = true;

        public Action? OnLog { get; set; }

        public int Count => Volatile.Read(ref _count);

        public int FlushCount => Volatile.Read(ref _flushCount);

        public int DisposeCount => Volatile.Read(ref _disposeCount);

        public int CallsAfterDispose => Volatile.Read(ref _callsAfterDispose);

        public override void Flush()
        {
            CheckNotDisposed();
            CountsAtFlush.Enqueue(Count);
            Interlocked.Increment(ref _flushCount);
        }

        public override void Dispose() => Interlocked.Increment(ref _disposeCount);

        protected override void Log(LogMessage logMessage)
        {
            CheckNotDisposed();
            Interlocked.Increment(ref _count);
            if (KeepsMessages)
            {
                Messages.Enqueue(logMessage.Text.ToString());
                SequenceIds.Enqueue(logMessage.SequenceId);
            }

            OnLog?.Invoke();
            CheckNotDisposed();
        }

        private void CheckNotDisposed()
        {
            if (DisposeCount != 0)
            {
                Interlocked.Increment(ref _callsAfterDispose);
            }
        }
    }
}
