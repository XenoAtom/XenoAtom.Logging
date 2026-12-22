// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Text;
using XenoAtom.Logging.Writers;

namespace XenoAtom.Logging.Tests;

[TestClass]
public class MemoryLogWriterTests
{
    [TestInitialize]
    public void Initialize() => LogManager.Shutdown();

    [TestCleanup]
    public void Cleanup() => LogManager.Shutdown();

    [TestMethod]
    [DataRow(1024)]
    [DataRow(4099)]
    public void KeepsTheLatestMessages(int capacity)
    {
        const int messageCount = 5000;
        using var writer = new MemoryLogWriter(capacity);
        var logger = Start(writer);
        for (var i = 0; i < messageCount; i++)
        {
            logger.Info($"{i} {new string('x', i % 97)}");
            var numbers = GetNumbers(writer.ToArray());
            Assert.AreEqual(writer.Count, numbers.Count);
            Assert.AreEqual(i, numbers[^1]);
            Assert.AreEqual(i, numbers[0] + numbers.Count - 1, "The messages are consecutive");
        }

        Assert.AreEqual(messageCount, writer.Count + writer.OverwrittenCount);
        Assert.IsTrue(writer.Count > 3);

        // The messages remain after the end of logging
        LogManager.Shutdown();
        Assert.AreEqual(messageCount - 1, GetNumbers(writer.ToArray())[^1]);
        writer.Clear();
        Assert.AreEqual(0, writer.Count);
        Assert.IsEmpty(writer.ToArray());
    }

    [TestMethod]
    public void CopyLatestTo_CopiesTheNewestThatFit()
    {
        using var writer = new MemoryLogWriter(4096);
        var logger = Start(writer);
        for (var i = 0; i < 100; i++)
        {
            logger.Info($"{i}");
        }

        var all = writer.ToArray();
        for (var length = 0; length <= all.Length + 10; length++)
        {
            var buffer = new byte[length];
            var written = writer.CopyLatestTo(buffer);
            Assert.IsTrue(written <= length);
            Assert.IsTrue(all.AsSpan().EndsWith(buffer.AsSpan(0, written)));
            var numbers = GetNumbers(buffer.AsSpan(0, written));
            Assert.IsTrue(numbers.Count == 0 || numbers[^1] == 99);
        }

        Assert.AreEqual(all.Length, writer.CopyLatestTo(new byte[all.Length]));
    }

    [TestMethod]
    public void TruncatesLongMessages()
    {
        using var writer = new MemoryLogWriter(2048, maxRecordSize: 256);
        Start(writer).Info(new string('x', 10_000));

        LogRecord.Read(writer.ToArray(), out var record, out var size);
        Assert.IsTrue(record.IsTruncated);
        Assert.IsTrue(size <= 256);
    }

    [TestMethod]
    public void ReplayTo_GivesMessagesToAnotherWriter()
    {
        using var memory = new MemoryLogWriter();
        var logger = Start(memory);
        logger.Debug("debug");
        logger.Info(new LogProperties { ("id", 1) }, "info");
        logger.Error(new InvalidOperationException("boom"), "error");

        using var stream = new MemoryStream();
        using var target = new StreamLogWriter(stream) { MinimumLevel = LogLevel.Info };
        target.RejectFilters.Add(static message => message.Text is "rejected");
        logger.Info("rejected");

        Assert.AreEqual(4, memory.ReplayTo(target));
        var text = Encoding.UTF8.GetString(stream.ToArray());
        Assert.DoesNotContain("debug", text);
        Assert.DoesNotContain("rejected", text);
        Assert.Contains("Tests.Memory info", text);
        Assert.Contains("InvalidOperationException: boom", text);

        // The target is not in the configuration, and the source did not receive its own messages
        Assert.AreEqual(4, memory.Count);
        Assert.ThrowsExactly<ArgumentException>(() => memory.ReplayTo(memory));
    }

    [TestMethod]
    public void ConcurrentWritesAndReads_KeepValidRecords()
    {
        using var writer = new MemoryLogWriter(8192);
        var logger = Start(writer);
        var isDone = false;
        var reader = Task.Run(() =>
        {
            var buffer = new byte[4096];
            while (!Volatile.Read(ref isDone))
            {
                _ = GetNumbers(writer.ToArray());
                _ = GetNumbers(buffer.AsSpan(0, writer.CopyLatestTo(buffer)));
            }
        });

        Parallel.For(0, 100_000, i => logger.Info($"{i}"));
        Volatile.Write(ref isDone, true);
        reader.GetAwaiter().GetResult();
        Assert.AreEqual(100_000, writer.Count + writer.OverwrittenCount);
    }

    [TestMethod]
    public void Constructor_ValidatesSizes()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => new MemoryLogWriter(1023));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => new MemoryLogWriter(1024, 255));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => new MemoryLogWriter(1024, 1025));
    }

    [TestMethod]
    public void Dispatch_BoundsRecursiveReplay()
    {
        using var memory = new MemoryLogWriter();
        Start(memory).Info("record");
        LogManager.Shutdown();
        var records = memory.ToArray();
        using var target = new RecursiveReplayWriter(records);

        Assert.AreEqual(OperationStatus.Done, LogRecord.Read(records, out var record, out _));
        Assert.IsTrue(target.Dispatch(record));
        Assert.AreEqual(2, target.Count);
    }

    [TestMethod]
    public void ReplayTo_WriterThatLogs_DoesNotReplayNewMessages()
    {
        using var memory = new MemoryLogWriter();
        var logger = Start(memory);
        logger.Info("original");
        using var target = new LoggingReplayWriter(logger);

        Assert.AreEqual(1, memory.ReplayTo(target));
        Assert.AreEqual(2, memory.Count);
        Assert.AreEqual(1, target.Count);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ReplayTo_LosesNothing_WhenAWriterIsAddedWhileOthersLog(bool isAsync)
    {
        const int threadCount = 4;
        const int messageCount = 1000;
        for (var round = 0; round < 10; round++)
        {
            using var memory = new MemoryLogWriter();
            var config = new LogManagerConfig { OverflowMode = LoggerOverflowMode.Block, RootLogger = { MinimumLevel = LogLevel.Trace, Writers = { memory } } };
            if (isAsync)
            {
                LogManager.InitializeForAsync(config);
            }
            else
            {
                LogManager.Initialize(config);
            }

            var logger = LogManager.GetLogger("Tests.Memory");
            using var isStarted = new CountdownEvent(threadCount);
            var tasks = Enumerable.Range(0, threadCount).Select(thread => Task.Factory.StartNew(() =>
            {
                for (var i = 0; i < messageCount; i++)
                {
                    logger.Info($"{(thread * messageCount) + i}");
                    if (i == messageCount / 4)
                    {
                        isStarted.Signal();
                    }
                }
            }, TaskCreationOptions.LongRunning)).ToArray();
            isStarted.Wait();

            // The sequence of the documentation
            var target = new NumberWriter();
            config.RootLogger.Writers.Add(target);
            config.ApplyChanges();
            Assert.IsTrue(LogManager.Flush());
            memory.ReplayTo(target);

            Task.WaitAll(tasks);
            LogManager.Shutdown();
            Assert.AreEqual(0, memory.OverwrittenCount);
            Assert.HasCount(threadCount * messageCount, target.GetNumbers(), $"Round {round}");
        }
    }

    private static Logger Start(LogWriter writer)
    {
        LogManager.Initialize(new LogManagerConfig { ThrowOnWriterError = true, RootLogger = { MinimumLevel = LogLevel.Trace, Writers = { writer } } });
        return LogManager.GetLogger("Tests.Memory");
    }

    private static List<int> GetNumbers(ReadOnlySpan<byte> records)
    {
        var numbers = new List<int>();
        while (!records.IsEmpty)
        {
            Assert.AreEqual(OperationStatus.Done, LogRecord.Read(records, out var record, out var size));
            var text = Encoding.UTF8.GetString(record.Text);
            numbers.Add(int.Parse(text.Split(' ')[0]));
            records = records[size..];
        }

        return numbers;
    }

    private sealed class NumberWriter : LogWriter
    {
        private readonly HashSet<int> _numbers = [];

        // Messages come from the configuration and from the replay at the same time
        protected override void Log(LogMessage logMessage)
        {
            lock (_numbers)
            {
                _numbers.Add(int.Parse(logMessage.Text));
            }
        }

        public HashSet<int> GetNumbers()
        {
            lock (_numbers)
            {
                return [.. _numbers];
            }
        }
    }

    private sealed class RecursiveReplayWriter(byte[] records) : LogWriter
    {
        public int Count { get; private set; }

        protected override void Log(LogMessage logMessage)
        {
            // Bound the test itself so an unfixed implementation does not overflow the process stack.
            if (++Count < 5)
            {
                LogRecord.Read(records, out var record, out _);
                Dispatch(record);
            }
        }
    }

    private sealed class LoggingReplayWriter(Logger logger) : LogWriter
    {
        public int Count { get; private set; }

        protected override void Log(LogMessage logMessage)
        {
            Count++;
            logger.Info("during replay");
        }
    }
}
