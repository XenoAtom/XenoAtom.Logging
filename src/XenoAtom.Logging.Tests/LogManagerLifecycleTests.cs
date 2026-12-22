// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Collections.Concurrent;
using XenoAtom.Logging.Writers;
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
    public void SynchronousLog_AfterWarmup_DoesNotAllocatePerMessage()
    {
        LogManager.Initialize(CreateConfig(new TestWriter { KeepsMessages = false }));
        var logger = LogManager.GetLogger("Tests.Lifecycle.Allocations");
        for (var i = 0; i < 1000; i++) logger.Info($"value {i}");

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 10_000; i++) logger.Info($"value {i}");
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.AreEqual(0, allocated, "The steady-state synchronous path must not allocate per message.");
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
    public void GetLogger_BeforeApplyChanges_UsesPublishedConfiguration(bool isAsync)
    {
        var original = new TestWriter();
        var replacement = new TestWriter();
        var config = CreateConfig(original);
        Start(config, isAsync);

        config.RootLogger.Writers.Clear();
        config.RootLogger.Writers.Add(replacement);
        config.Loggers.Add("Tests.Lifecycle.Unpublished", LogLevel.None);
        var logger = LogManager.GetLogger($"Tests.Lifecycle.Unpublished.{Guid.NewGuid():N}");
        logger.Info("before apply");
        Assert.IsTrue(LogManager.Flush(TestTimeout));
        CollectionAssert.AreEqual(new[] { "before apply" }, original.Messages.ToArray());
        Assert.AreEqual(0, replacement.Count);

        config.ApplyChanges();
        Assert.IsFalse(logger.IsEnabled(LogLevel.Info));
        Assert.AreEqual(1, original.DisposeCount);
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
    public void Flush_WithPendingRetirement_WaitsForRemovedWriter(bool isAsync)
    {
        var writer = new TestWriter();
        var config = CreateConfig(writer);
        config.ShutdownTimeout = TimeSpan.FromMilliseconds(50);
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.FlushRetired");
        logger.Info("before removal");
        var generation = logger.State!.Generation;
        var thread = LogThreadState.Current;
        Assert.IsTrue(generation.TryEnter(thread, out var nested));
        try
        {
            config.RootLogger.Writers.Clear();
            config.ApplyChanges();
            Assert.AreEqual(0, writer.DisposeCount);
            Assert.IsFalse(LogManager.Flush(TimeSpan.FromMilliseconds(50)),
                "Flush must not succeed while an earlier generation still owns unflushed writers.");
        }
        finally
        {
            generation.Exit(thread, nested);
        }

        Assert.IsTrue(LogManager.Flush(TestTimeout));
        Assert.AreEqual(1, writer.DisposeCount);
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
    public void FlushLevel_ConcurrentWrites_FlushesTheLastCompletedWrite()
    {
        using var entered = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var calls = 0;
        var written = 0;
        var flushed = new ConcurrentQueue<int>();
        var writer = new TestWriter
        {
            OnLog = () =>
            {
                if (Interlocked.Increment(ref calls) == 1)
                {
                    entered.Set();
                    if (!release.Wait(TestTimeout)) throw new TimeoutException();
                }

                Interlocked.Increment(ref written);
            },
            OnFlush = () => flushed.Enqueue(Volatile.Read(ref written))
        };
        LogManager.Initialize(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.Lifecycle.ConcurrentFatal");
        var first = Task.Run(() => logger.Fatal("first"));
        try
        {
            Assert.IsTrue(entered.Wait(TestTimeout));
            logger.Fatal("second");
        }
        finally
        {
            release.Set();
            Assert.IsTrue(first.Wait(TestTimeout));
        }

        Assert.AreEqual(0, writer.ErrorCount);
        CollectionAssert.AreEqual(new[] { 1, 2 }, flushed.ToArray());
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
        Assert.IsTrue(LogManager.Flush(TestTimeout));
        Assert.IsTrue(LogManager.Flush(TestTimeout));
        Assert.IsTrue(LogManager.Shutdown(TestTimeout).IsComplete);
        Assert.AreEqual(1, calls, "A message from the error handler must not invoke that handler again.");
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
    [DataRow(false)]
    [DataRow(true)]
    public void TimeProvider_ThatThrows_DoesNotAffectLogCalls(bool isAsync)
    {
        var writer = new TestWriter();
        var errors = new ConcurrentQueue<LogError>();
        var config = CreateConfig(writer);
        config.TimeProvider = new ThrowingTimeProvider();
        config.IncludeMonotonicTime = true;
        config.ErrorHandler = errors.Enqueue;
        Start(config, isAsync);
        var logger = LogManager.GetLogger("Tests.Lifecycle.Clock");
        logger.Info("first");
        logger.Info($"second {2}");

        Assert.IsTrue(LogManager.Shutdown(TestTimeout).IsComplete);
        CollectionAssert.AreEqual(new[] { "first", "second 2" }, writer.Messages.ToArray());
        Assert.AreEqual(2, errors.Count);
        Assert.IsTrue(errors.All(static error => error is { Kind: LogErrorKind.Internal, Exception: NotSupportedException }));
    }

    [TestMethod]
    public void DropNotice_WithWriterThatLogs_DoesNotFeedItself()
    {
        var logger = LogManager.GetLogger("Tests.Lifecycle.NoticeRecursion");
        var writer = new TestWriter { OnLog = () => logger.Info("nested") };
        LogManager.InitializeForAsync(CreateConfig(writer));
        logger.Info("outer");

        // Flush also emits pending drop notices. Repeating it must not create more work.
        for (var i = 0; i < 8; i++)
        {
            Assert.IsTrue(LogManager.Flush(TestTimeout));
        }

        Assert.AreEqual(1, writer.Messages.Count(static x => x.Contains("log messages were dropped", StringComparison.Ordinal)));
        Assert.AreEqual(0, writer.ErrorCount);
    }

    [TestMethod]
    public void AsyncBatchCallback_ThatLogs_DoesNotFeedItself()
    {
        var logger = LogManager.GetLogger("Tests.Lifecycle.BatchRecursion");
        var batches = 0;
        var writer = new TestWriter
        {
            OnFlush = () =>
            {
                var next = Volatile.Read(ref batches) + 1;
                if (next < 32) logger.Info("from batch");
                Volatile.Write(ref batches, next);
            }
        };
        var config = CreateConfig(writer);
        config.AsyncBatchSize = 1;
        LogManager.InitializeForAsync(config);
        logger.Info("outer");
        WaitUntil(() => Volatile.Read(ref batches) >= 2);
        Assert.IsTrue(LogManager.Shutdown(TestTimeout).IsComplete);

        Assert.AreEqual(2, writer.Messages.Count(static message => !message.Contains("log messages were dropped", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void AsyncBatchFailure_FromErrorHandlerMessage_DoesNotCallHandlerAgain()
    {
        var logger = LogManager.GetLogger("Tests.Lifecycle.BatchErrorRecursion");
        var batches = 0;
        var calls = 0;
        var writer = new TestWriter
        {
            OnFlush = () =>
            {
                if (Interlocked.Increment(ref batches) <= 2) throw new IOException("batch failed");
            }
        };
        var config = CreateConfig(writer);
        config.AsyncBatchSize = 1;
        config.ErrorHandler = _ =>
        {
            Interlocked.Increment(ref calls);
            logger.Info("from handler");
        };
        LogManager.InitializeForAsync(config);
        logger.Info("outer");
        WaitUntil(() => Volatile.Read(ref batches) >= 2);
        Assert.IsTrue(LogManager.Shutdown(TestTimeout).IsComplete);

        Assert.AreEqual(1, calls, "The batch failure of the handler's own message must not invoke it again.");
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
    [DataRow(false, false)]
    [DataRow(false, true)]
    [DataRow(true, false)]
    [DataRow(true, true)]
    public void Shutdown_WhenCleanupFails_DoesNotReportSuccess(bool isAsync, bool failDispose)
    {
        static void Fail() => throw new IOException("cleanup failed");
        var failing = new TestWriter
        {
            OnFlush = failDispose ? null : Fail,
            OnDispose = failDispose ? Fail : null
        };
        var healthy = new TestWriter();
        Start(CreateConfig(failing, healthy), isAsync);

        var result = LogManager.Shutdown(TestTimeout);

        Assert.IsFalse(result.IsComplete, "A failed flush or disposal must not be reported as a successful shutdown.");
        Assert.AreEqual(1, failing.ErrorCount);
        Assert.AreEqual(1, healthy.DisposeCount);
    }

    [TestMethod]
    public void SynchronousRetirement_UsesDedicatedBackgroundThread()
    {
        Thread? cleanupThread = null;
        var isBackground = false;
        var isThreadPoolThread = true;
        var writer = new TestWriter
        {
            OnDispose = () =>
            {
                cleanupThread = Thread.CurrentThread;
                isBackground = cleanupThread.IsBackground;
                isThreadPoolThread = cleanupThread.IsThreadPoolThread;
            }
        };
        LogManager.Initialize(CreateConfig(writer));

        Assert.IsTrue(LogManager.Shutdown(TestTimeout).IsComplete);
        Assert.IsNotNull(cleanupThread);
        Assert.IsTrue(isBackground);
        Assert.IsFalse(isThreadPoolThread, "Retirement must not depend on thread-pool availability.");
        Assert.AreNotSame(Thread.CurrentThread, cleanupThread);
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
    public void AsyncLogWriter_DisposedAfterTimeout_CountsDiscardedMessages()
    {
        var writer = new TestWriter { OnLog = static () => Thread.Sleep(20) };
        var asyncWriter = new AsyncLogWriter(writer, new AsyncLogWriterOptions { ShutdownTimeout = TimeSpan.FromMilliseconds(100) });
        LogManager.Initialize(CreateConfig(asyncWriter));
        var logger = LogManager.GetLogger("Tests.Lifecycle.Discarded");
        for (var i = 0; i < 1000; i++) logger.Info("message");

        LogManager.Shutdown(TestTimeout);
        Assert.IsTrue(writer.Count < 1000);
        Assert.AreEqual(1000, asyncWriter.DroppedMessages + writer.Count);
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
    [DataRow(false, false)]
    [DataRow(false, true)]
    [DataRow(true, false)]
    [DataRow(true, true)]
    public void SynchronousRetirement_WithStuckCleanup_RespectsTimeout(bool shutdown, bool blockDispose)
    {
        using var entered = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        void Block()
        {
            entered.Set();
            if (!release.Wait(TestTimeout)) throw new TimeoutException();
        }

        var writer = new TestWriter
        {
            OnFlush = blockDispose ? null : Block,
            OnDispose = blockDispose ? Block : null
        };
        var errors = new ConcurrentQueue<LogError>();
        var config = CreateConfig(writer);
        config.ShutdownTimeout = TimeSpan.FromMilliseconds(50);
        config.ErrorHandler = errors.Enqueue;
        LogManager.Initialize(config);
        LogShutdownResult result = default;
        var retire = Task.Run(() =>
        {
            if (shutdown)
            {
                result = LogManager.Shutdown();
            }
            else
            {
                config.RootLogger.Writers.Clear();
                config.ApplyChanges();
            }
        });
        try
        {
            Assert.IsTrue(entered.Wait(TestTimeout));
            Assert.IsTrue(retire.Wait(TimeSpan.FromSeconds(2)), "Writer cleanup bypassed the retirement timeout.");
            Assert.IsFalse(result.WritersClosed);
            Assert.AreEqual(0, writer.DisposeCount);
            Assert.IsTrue(errors.Any(static error => error.Kind == LogErrorKind.Shutdown));
        }
        finally
        {
            release.Set();
            Assert.IsTrue(retire.Wait(TestTimeout));
            WaitUntil(() => writer.DisposeCount == 1);
        }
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

    private sealed class ThrowingTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => throw new NotSupportedException("clock");

        public override long GetTimestamp() => throw new NotSupportedException("clock");
    }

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

        public Action? OnFlush { get; init; }

        public Action? OnDispose { get; init; }

        public int Count => Volatile.Read(ref _count);

        public int FlushCount => Volatile.Read(ref _flushCount);

        public int DisposeCount => Volatile.Read(ref _disposeCount);

        public int CallsAfterDispose => Volatile.Read(ref _callsAfterDispose);

        public override void Flush()
        {
            CheckNotDisposed();
            OnFlush?.Invoke();
            CountsAtFlush.Enqueue(Count);
            Interlocked.Increment(ref _flushCount);
        }

        public override void Dispose()
        {
            OnDispose?.Invoke();
            Interlocked.Increment(ref _disposeCount);
        }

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
