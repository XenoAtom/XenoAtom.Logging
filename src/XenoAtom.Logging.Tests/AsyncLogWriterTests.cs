// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Collections.Concurrent;
using XenoAtom.Logging.Writers;

namespace XenoAtom.Logging.Tests;

[TestClass]
public class AsyncLogWriterTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    [TestInitialize]
    public void Initialize() => LogManager.Shutdown();

    [TestCleanup]
    public void Cleanup() => LogManager.Shutdown();

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void SlowWriter_DoesNotDelayTheOthers(bool isAsync)
    {
        using var gate = new ManualResetEventSlim(false);
        var slow = new TestWriter { OnLog = _ => gate.Wait(Timeout) };
        var fast = new TestWriter();
        var logger = Start(isAsync, [new AsyncLogWriter(slow), fast]);

        for (var i = 0; i < 100; i++)
        {
            logger.Info($"{i}");
        }

        Assert.IsTrue(SpinWait.SpinUntil(() => fast.Count == 100, Timeout));
        Assert.AreEqual(0, slow.Count);
        gate.Set();
        Assert.IsTrue(LogManager.Flush(Timeout));
        Assert.AreEqual(100, slow.Count);
        Assert.IsTrue(slow.FlushCount > 0);
    }

    [TestMethod]
    public void Message_IsTheSameForTheOtherWriter()
    {
        var direct = new TestWriter();
        var queued = new TestWriter();
        var logger = Start(isAsync: false, [direct, new AsyncLogWriter(queued)]);
        using (logger.BeginScope(new LogProperties { ("scope", 1) }))
        {
            logger.Error(new LogEventId(1, "Evt"), new InvalidOperationException("boom"), new LogProperties { ("id", 2) }, $"text {42}");
        }

        LogManager.Shutdown();
        CollectionAssert.AreEqual(direct.Records.Single(), queued.Records.Single());
        Assert.AreSame(direct.LastAttachment, queued.LastAttachment);
        Assert.IsInstanceOfType<InvalidOperationException>(queued.LastAttachment);
    }

    [TestMethod]
    public void Shutdown_WritesTheQueue_ThenDisposesTheOtherWriterOnce()
    {
        var inner = new TestWriter { OnLog = _ => Thread.Sleep(1) };
        var logger = Start(isAsync: false, [new AsyncLogWriter(inner)]);
        for (var i = 0; i < 50; i++)
        {
            logger.Info("text");
        }

        Assert.IsTrue(LogManager.Shutdown().IsComplete);
        Assert.AreEqual(50, inner.Count);
        Assert.AreEqual(1, inner.DisposeCount);
        Assert.IsTrue(inner.FlushCount > 0);
    }

    [TestMethod]
    public void FullQueue_DropsMessagesAndNotifies()
    {
        using var gate = new ManualResetEventSlim(false);
        var inner = new TestWriter { OnLog = _ => gate.Wait(Timeout) };
        var writer = new AsyncLogWriter(inner, new AsyncLogWriterOptions { QueueCapacity = 8 });
        var logger = Start(isAsync: false, [writer]);
        for (var i = 0; i < 100; i++)
        {
            logger.Info("text");
        }

        var droppedCount = writer.DroppedMessages;
        Assert.IsTrue(droppedCount >= 90);
        gate.Set();
        LogManager.Shutdown();
        Assert.AreEqual(100 - droppedCount + 1, inner.Count);
        Assert.AreEqual(1, inner.Texts.Count(text => text.StartsWith($"{droppedCount} log messages were dropped", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void BlockMode_LosesNothing()
    {
        var inner = new TestWriter();
        var logger = Start(isAsync: false, [new AsyncLogWriter(inner, new AsyncLogWriterOptions { QueueCapacity = 4, OverflowMode = LoggerOverflowMode.Block })]);
        Parallel.For(0, 20_000, _ => logger.Info("text"));
        Assert.IsTrue(LogManager.Shutdown().IsComplete);
        Assert.AreEqual(20_000, inner.Count);
    }

    [TestMethod]
    public void BlockMode_WithAnAsyncManager_LosesNothing()
    {
        var inner = new TestWriter();
        var writer = new AsyncLogWriter(inner, new AsyncLogWriterOptions { QueueCapacity = 4, OverflowMode = LoggerOverflowMode.Block });
        LogManager.InitializeForAsync(new LogManagerConfig
        {
            AsyncLogMessageQueueCapacity = 8,
            OverflowMode = LoggerOverflowMode.Block,
            ShutdownTimeout = Timeout,
            RootLogger = { MinimumLevel = LogLevel.Info, Writers = { writer } }
        });
        var logger = LogManager.GetLogger("Tests.AsyncWriter.BothBlock");
        Parallel.For(0, 20_000, _ => logger.Info("text"));
        Assert.IsTrue(LogManager.Shutdown().IsComplete);
        Assert.AreEqual(20_000, inner.Count);
        Assert.AreEqual(0, writer.DroppedMessages);
    }

    [TestMethod]
    public void LevelsAndFilters_OfTheOtherWriterApply()
    {
        var inner = new TestWriter { MinimumLevel = LogLevel.Info };
        inner.RejectFilters.Add(static message => message.Text is "rejected");
        var logger = Start(isAsync: false, [new AsyncLogWriter(inner)]);
        logger.Debug("debug");
        logger.Info("rejected");
        logger.Info("accepted");
        LogManager.Shutdown();

        Assert.AreEqual(1, inner.Count);
        Assert.AreEqual("accepted", inner.Texts.Single());
    }

    [TestMethod]
    public void Errors_GoToTheErrorHandler()
    {
        var errors = new List<LogError>();
        var inner = new TestWriter { OnLog = static _ => throw new InvalidOperationException("boom") };
        var logger = Start(isAsync: false, [new AsyncLogWriter(inner)], errors);
        logger.Info("one");
        logger.Info("two");
        LogManager.Flush(Timeout);

        Assert.AreEqual(2, LogManager.GetDiagnostics().ErrorCount);
        Assert.AreEqual(2, inner.ErrorCount);
        LogManager.Shutdown();
        Assert.HasCount(2, errors);
        Assert.AreSame(inner, errors[0].Writer);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WriterThatLogs_DoesNotFeedItselfForever(bool isAsync)
    {
        Logger logger = null!;
        var inner = new TestWriter { OnLog = _ => logger.Info("nested") };
        logger = Start(isAsync, [new AsyncLogWriter(inner, new AsyncLogWriterOptions { OverflowMode = LoggerOverflowMode.Block, QueueCapacity = 2 })]);
        logger.Info("first");
        Assert.IsTrue(LogManager.Flush(Timeout));
        Assert.IsTrue(SpinWait.SpinUntil(() => inner.Count >= 2, Timeout));
        Assert.IsTrue(LogManager.Shutdown().IsComplete);
        Assert.AreEqual(2, inner.Count);
    }

    [TestMethod]
    public void Batches_EndWithTheirOwnSettings()
    {
        var inner = new TestWriter();
        var writer = new AsyncLogWriter(inner, new AsyncLogWriterOptions { BatchSize = 10, FlushOnIdle = false, FlushInterval = TimeSpan.FromHours(1) });
        var logger = Start(isAsync: true, [writer]);
        for (var i = 0; i < 25; i++)
        {
            logger.Info("text");
        }

        Assert.IsTrue(SpinWait.SpinUntil(() => inner.Count == 25, Timeout));
        Assert.IsTrue(SpinWait.SpinUntil(() => inner.FlushCount == 2, Timeout));
    }

    [TestMethod]
    public void Constructor_ValidatesOptions()
    {
        using var inner = new TestWriter();
        Assert.ThrowsExactly<ArgumentNullException>(static () => new AsyncLogWriter(null!));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AsyncLogWriter(inner, new AsyncLogWriterOptions { QueueCapacity = 0 }));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AsyncLogWriter(inner, new AsyncLogWriterOptions { BatchSize = 0 }));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AsyncLogWriter(inner, new AsyncLogWriterOptions { ShutdownTimeout = TimeSpan.FromSeconds(-5) }));
    }

    [TestMethod]
    public void StandaloneDispatch_OverflowProducesAValidNotice()
    {
        using var memory = new MemoryLogWriter();
        Start(isAsync: false, [memory]).Info("record");
        LogManager.Shutdown();
        var records = memory.ToArray();
        using var entered = new ManualResetEventSlim(false);
        using var release = new ManualResetEventSlim(false);
        var inner = new TestWriter { OnLog = _ => { entered.Set(); release.Wait(Timeout); } };
        using var writer = new AsyncLogWriter(inner, new AsyncLogWriterOptions { QueueCapacity = 1 });
        try
        {
            LogRecord.Read(records, out var record, out _);
            writer.Dispatch(record);
            Assert.IsTrue(entered.Wait(Timeout));
            writer.Dispatch(record);
            writer.Dispatch(record);
        }
        finally
        {
            release.Set();
        }

        Assert.IsTrue(writer.Flush(Timeout));
        Assert.AreEqual(1, writer.DroppedMessages);
        Assert.AreEqual(0, inner.ErrorCount);
        Assert.AreEqual(3, inner.Count);
        Assert.IsTrue(inner.Texts.Any(text => text.StartsWith("1 log messages were dropped", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void Dispose_DoesNotDisposeAnActiveWriter()
    {
        using var entered = new ManualResetEventSlim(false);
        using var release = new ManualResetEventSlim(false);
        var inner = new TestWriter { OnLog = _ => { entered.Set(); release.Wait(Timeout); } };
        var writer = new AsyncLogWriter(inner, new AsyncLogWriterOptions { ShutdownTimeout = TimeSpan.FromMilliseconds(20) });
        var logger = Start(isAsync: false, [writer]);
        logger.Info("active");
        Assert.IsTrue(entered.Wait(Timeout));
        try
        {
            writer.Dispose();
            Assert.AreEqual(0, inner.DisposeCount);
        }
        finally
        {
            release.Set();
        }

        Assert.IsTrue(SpinWait.SpinUntil(() => inner.DisposeCount == 1, Timeout));
        Assert.AreEqual(1, inner.Count);
    }

    [TestMethod]
    public void Dispose_RacingDirectDispatch_DrainsAdmittedMessages()
    {
        using var memory = new MemoryLogWriter(256 * 1024, 128 * 1024);
        Start(isAsync: false, [memory]).Info(new string('x', 64 * 1024));
        LogManager.Shutdown();
        var records = memory.ToArray();

        // A thread per lane, because the iterations wait for tasks of the thread pool
        var failures = new ConcurrentQueue<Exception>();
        var lanes = Enumerable.Range(0, 4).Select(_ => new Thread(() =>
        {
            try
            {
                for (var iteration = 0; iteration < 250; iteration++) RunIteration(iteration);
            }
            catch (Exception exception)
            {
                failures.Enqueue(exception);
            }
        })).ToArray();
        foreach (var lane in lanes) lane.Start();
        foreach (var lane in lanes) lane.Join();
        Assert.IsTrue(failures.IsEmpty, failures.FirstOrDefault()?.ToString());

        void RunIteration(int iteration)
        {
            var inner = new CountingWriter();
            using var writer = new AsyncLogWriter(inner, new AsyncLogWriterOptions
            {
                QueueCapacity = 2, OverflowMode = LoggerOverflowMode.Block, ShutdownTimeout = Timeout
            });
            using var ready = new CountdownEvent(2);
            using var start = new ManualResetEventSlim(false);
            var accepted = 0;
            var producers = Enumerable.Range(0, 2).Select(index => Task.Run(() =>
            {
                ready.Signal();
                start.Wait(Timeout);
                for (var i = 0; i < 100; i++)
                {
                    LogRecord.Read(records, out var record, out _);
                    try
                    {
                        if (writer.Dispatch(record))
                        {
                            Interlocked.Increment(ref accepted);
                        }
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }
                }
            })).ToArray();

            Assert.IsTrue(ready.Wait(Timeout));
            start.Set();
            Assert.IsTrue(SpinWait.SpinUntil(() => inner.Count > 0, Timeout));
            writer.Dispose();
            Assert.IsTrue(Task.WaitAll(producers, Timeout));
            Assert.AreEqual(accepted, inner.Count, $"Iteration {iteration}: {writer.QueueLength} messages were left in a stopped queue.");
            Assert.AreEqual(0, writer.QueueLength);
        }
    }

    private static Logger Start(bool isAsync, LogWriter[] writers, List<LogError>? errors = null)
    {
        var config = new LogManagerConfig { ShutdownTimeout = Timeout, OverflowMode = LoggerOverflowMode.Drop, RootLogger = { MinimumLevel = LogLevel.Trace } };
        if (errors is not null)
        {
            config.ErrorHandler = errors.Add;
        }

        foreach (var writer in writers)
        {
            config.RootLogger.Writers.Add(writer);
        }

        if (isAsync)
        {
            LogManager.InitializeForAsync(config);
        }
        else
        {
            LogManager.Initialize(config);
        }

        return LogManager.GetLogger("Tests.AsyncWriter");
    }

    private sealed class TestWriter : LogWriter
    {
        private int _count;
        private int _flushCount;

        public Action<string>? OnLog { get; init; }

        public int Count => Volatile.Read(ref _count);

        public int FlushCount => Volatile.Read(ref _flushCount);

        public int DisposeCount { get; private set; }

        public List<byte[]> Records { get; } = [];

        public object? LastAttachment { get; private set; }

        public List<string> Texts { get; } = [];

        protected override void Log(LogMessage logMessage)
        {
            var text = logMessage.Text.ToString();
            OnLog?.Invoke(text);
            var buffer = new byte[LogRecord.GetMaxEncodedSize(logMessage)];
            LogRecord.TryEncode(logMessage, buffer, out var length);
            lock (Records)
            {
                Records.Add(buffer[..length]);
                LastAttachment = logMessage.Attachment;
                Texts.Add(text);
            }

            Interlocked.Increment(ref _count);
        }

        public override void Flush() => Interlocked.Increment(ref _flushCount);

        public override void Dispose() => DisposeCount++;
    }

    private sealed class CountingWriter : LogWriter
    {
        private int _count;

        public int Count => Volatile.Read(ref _count);

        protected override void Log(LogMessage logMessage) => Interlocked.Increment(ref _count);
    }
}
