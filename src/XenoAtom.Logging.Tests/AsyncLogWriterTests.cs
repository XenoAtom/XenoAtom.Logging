// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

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
}
