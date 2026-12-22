// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Buffers.Binary;
using System.Text;

namespace XenoAtom.Logging.Tests;

[TestClass]
public partial class LogRecordTests
{
    [TestInitialize]
    public void Initialize() => LogManager.Shutdown();

    [TestCleanup]
    public void Cleanup() => LogManager.Shutdown();

    [TestMethod]
    public void Record_KeepsTheWholeMessage()
    {
        var bytes = Encode(LogCompleteMessage);

        Assert.AreEqual(OperationStatus.Done, LogRecord.Read(bytes, out var record, out var bytesConsumed));
        Assert.AreEqual(bytes.Length, bytesConsumed);
        Assert.AreEqual(LogLevel.Error, record.Level);
        Assert.IsTrue(record.SequenceId > 0);
        Assert.IsTrue((DateTime.UtcNow - record.Timestamp).Duration() < TimeSpan.FromMinutes(1));
        Assert.AreEqual(DateTimeKind.Utc, record.Timestamp.Kind);
        Assert.IsNotNull(record.MonotonicTime);
        Assert.AreEqual(Environment.CurrentManagedThreadId, record.ThreadId);
        Assert.AreEqual("Tests.Record", GetString(record.LoggerName));
        Assert.AreEqual(-7, record.EventId);
        Assert.AreEqual("Évt", GetString(record.EventName));
        Assert.AreEqual("Disk {path}", GetString(record.MessageTemplate));
        Assert.AreEqual("Disk /mnt/é😀", GetString(record.Text));
        Assert.Contains("InvalidOperationException: boom", GetString(record.ExceptionText));
        Assert.IsFalse(record.IsMarkup);
        Assert.IsFalse(record.IsTruncated);

        Assert.AreEqual("path=/mnt/é😀:Text free=12:Integer ratio=0.5:FloatingPoint ok=False:Boolean none=null:Null", Describe(record.Properties));
        Assert.IsTrue(record.Properties.TryGetProperty("free"u8, out var free));
        Assert.IsTrue(free.TryGetValue<long>(out var freeValue));
        Assert.AreEqual(12, freeValue);
        Assert.IsTrue(record.Properties.TryGetProperty("none"u8, out var none));
        Assert.IsFalse(none.TryGetValue<int>(out _));
        Assert.IsFalse(record.Properties.TryGetProperty("missing"u8, out _));

        Assert.AreEqual(2, record.Scopes.Count);
        Assert.AreEqual("outer=1:Integer | inner=2:Integer", Describe(record.Scopes));
    }

    [TestMethod]
    public void Encode_Succeeds_OnlyIfTheRecordFits()
    {
        var size = Encode(LogCompleteMessage).Length;
        var failures = 0;
        var success = false;
        Run(new ActionWriter(message =>
        {
            Assert.IsTrue(LogRecord.GetMaxEncodedSize(message) >= size);
            var buffer = new byte[size];
            for (var length = 0; length < size; length++)
            {
                Assert.IsFalse(LogRecord.TryEncode(message, buffer.AsSpan(0, length), out var written));
                Assert.AreEqual(0, written);
                failures++;
            }

            success = LogRecord.TryEncode(message, buffer, out var bytesWritten) && bytesWritten == size;
        }), LogCompleteMessage);

        Assert.AreEqual(size, failures);
        Assert.IsTrue(success);
    }

    [TestMethod]
    public void EncodeTruncated_GivesAValidRecord_ForAnySize()
    {
        var full = Encode(LogCompleteMessage);
        var checkedSizes = 0;
        Run(new ActionWriter(message =>
        {
            var buffer = new byte[full.Length];
            Assert.IsFalse(LogRecord.TryEncodeTruncated(message, buffer.AsSpan(0, LogRecord.MinimumSize - 1), out _));
            LogRecord.Read(full, out var fullRecord, out _);
            for (var length = LogRecord.MinimumSize; length <= full.Length; length++)
            {
                Assert.IsTrue(LogRecord.TryEncodeTruncated(message, buffer.AsSpan(0, length), out var written));
                Assert.IsTrue(written <= length);
                Assert.AreEqual(OperationStatus.Done, LogRecord.Read(buffer.AsSpan(0, written), out var record, out _));
                Assert.AreEqual(length < full.Length, record.IsTruncated);
                Assert.IsTrue(fullRecord.Text.StartsWith(record.Text));
                Assert.DoesNotContain('\uFFFD', GetString(record.Text));
                Assert.StartsWith(Describe(record.Properties), Describe(fullRecord.Properties));
                Assert.IsTrue(fullRecord.ExceptionText.StartsWith(record.ExceptionText));
                checkedSizes++;
            }
        }), LogCompleteMessage);

        Assert.AreEqual(full.Length - LogRecord.MinimumSize + 1, checkedSizes);
    }

    [TestMethod]
    public void Read_NeedsMoreData_ForAnyIncompleteRecord()
    {
        var bytes = Encode(LogCompleteMessage);
        for (var length = 0; length < bytes.Length; length++)
        {
            Assert.AreEqual(OperationStatus.NeedMoreData, LogRecord.Read(bytes.AsSpan(0, length), out _, out var consumed));
            Assert.AreEqual(0, consumed);
        }
    }

    [TestMethod]
    public void Read_IgnoresFieldsOfLaterVersions()
    {
        var bytes = Encode(logger => logger.Info("text"));
        const int addedHeader = 16;
        const int addedSections = 5;
        var extended = new byte[bytes.Length + addedHeader + addedSections];
        bytes.AsSpan(0, LogRecord.MinimumSize).CopyTo(extended);
        bytes.AsSpan(LogRecord.MinimumSize).CopyTo(extended.AsSpan(LogRecord.MinimumSize + addedHeader));
        BinaryPrimitives.WriteInt32LittleEndian(extended, extended.Length);
        BinaryPrimitives.WriteUInt16LittleEndian(extended.AsSpan(6), LogRecord.MinimumSize + addedHeader);

        Assert.AreEqual(OperationStatus.Done, LogRecord.Read(extended, out var record, out var consumed));
        Assert.AreEqual(extended.Length, consumed);
        Assert.AreEqual("text", GetString(record.Text));
    }

    [TestMethod]
    [DataRow(0, 79)] // Size
    [DataRow(4, 2)] // Version
    [DataRow(6, 79)] // Header size
    [DataRow(8, 0)] // Level
    [DataRow(8, 7)] // Level
    [DataRow(31, 0xFF)] // Timestamp
    [DataRow(44, 9)] // Number of properties
    [DataRow(51, 0xFF)] // Length of the logger name
    public void Read_RejectsInvalidFields(int offset, int value)
    {
        var bytes = Encode(LogCompleteMessage);
        if (offset < 4)
        {
            BinaryPrimitives.WriteInt32LittleEndian(bytes, value);
        }
        else
        {
            bytes[offset] = (byte)value;
        }

        Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(bytes, out _, out _));
    }

    [TestMethod]
    public void Read_NeverThrows_ForCorruptedBytes()
    {
        var original = Encode(LogCompleteMessage);
        var random = new Random(12345);
        var bytes = new byte[original.Length];
        var validCount = 0;
        for (var i = 0; i < 200_000; i++)
        {
            original.CopyTo(bytes, 0);
            for (var change = random.Next(1, 4); change > 0; change--)
            {
                // Half of the changes are in the header
                var offset = random.Next(random.Next(2) == 0 ? LogRecord.MinimumSize : bytes.Length);
                bytes[offset] = random.Next(3) switch { 0 => 0, 1 => 0xFF, _ => (byte)random.Next(256) };
            }

            if (LogRecord.Read(bytes, out var record, out _) == OperationStatus.Done)
            {
                validCount++;
                _ = record.MonotonicTime;
                _ = Describe(record.Properties);
                _ = Describe(record.Scopes);
            }
        }

        Assert.IsTrue(validCount > 0);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Dispatch_GivesTheSameMessageToWriters(bool isAsync)
    {
        var bytes = Encode(LogCompleteMessage);
        LogRecord.Read(bytes, out var record, out _);
        using var trusted = new LogProperties { ("component", "app-1"), ("path", "trusted") };

        var writer = new RecordWriter();
        Start(writer, isAsync);
        Assert.IsTrue(LogManager.Dispatch(record));
        Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record, trusted));
        LogManager.Shutdown();

        // The same message, encoded again, gives the same bytes
        CollectionAssert.AreEqual(bytes, writer.Records[0]);

        LogRecord.Read(writer.Records[1], out var second, out _);
        Assert.AreEqual("Received", GetString(second.LoggerName));
        Assert.AreEqual(record.SequenceId, second.SequenceId);
        Assert.AreEqual(record.Timestamp, second.Timestamp);
        Assert.IsTrue(second.Properties.TryGetProperty("path"u8, out var path));
        Assert.AreEqual("trusted", GetString(path.Value));
        Assert.AreEqual(7, second.Properties.Count);
    }

    [TestMethod]
    public void Dispatch_AppliesLevelsAndFilters()
    {
        var info = Encode(logger => logger.Info("info"));
        var warning = Encode(logger => logger.Warn("warning"));
        var writer = new RecordWriter();
        writer.RejectFilters.Add(static message => message.Text is "warning");
        Start(writer, isAsync: false, config => config.Loggers.Add("Quiet", LogLevel.Warn));

        LogRecord.Read(info, out var infoRecord, out _);
        LogRecord.Read(warning, out var warningRecord, out _);
        Assert.IsFalse(LogManager.GetLogger("Quiet").Dispatch(infoRecord));
        Assert.IsTrue(LogManager.GetLogger("Quiet").Dispatch(warningRecord));
        Assert.IsTrue(LogManager.GetLogger("Other").Dispatch(infoRecord));
        Assert.HasCount(1, writer.Records);

        LogManager.Shutdown();
        Assert.IsFalse(LogManager.Dispatch(infoRecord));
        Assert.ThrowsExactly<ArgumentException>(static () => LogManager.GetLogger("Other").Dispatch(default));
        Assert.ThrowsExactly<ArgumentException>(static () => LogManager.Dispatch(default));
    }

    [TestMethod]
    public void EncodeAndDispatch_DoNotAllocate()
    {
        var bytes = Encode(static logger =>
        {
            using var properties = new LogProperties { ("id", 42), ("user", "Ada") };
            logger.Info(new LogEventId(3, "Named"), properties, "text");
        });
        Start(new EncodingWriter(), isAsync: false);
        Dispatch(bytes, 100);

        var before = GC.GetAllocatedBytesForCurrentThread();
        Dispatch(bytes, 1000);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.IsLessThan(1000, allocated);

        static void Dispatch(byte[] bytes, int count)
        {
            for (var i = 0; i < count; i++)
            {
                LogRecord.Read(bytes, out var record, out _);
                LogManager.Dispatch(record);
            }
        }
    }

    [TestMethod]
    public void Encode_KeepsAtMost256Scopes()
    {
        var bytes = Encode(static logger =>
        {
            var scopes = new Stack<LogBeginScope>();
            for (var i = 0; i < 100_000; i++)
            {
                scopes.Push(logger.BeginScope(new LogProperties { ("i", i) }));
            }

            logger.Info("text");
            while (scopes.TryPop(out var scope))
            {
                scope.Dispose();
            }
        });

        Assert.AreEqual(OperationStatus.Done, LogRecord.Read(bytes, out var record, out _));
        Assert.IsTrue(record.IsTruncated);
        Assert.AreEqual(256, record.Scopes.Count);
        Assert.StartsWith("i=0:Integer | i=1:Integer", Describe(record.Scopes));
    }

    private static void LogCompleteMessage(Logger logger)
    {
        using (logger.BeginScope(new LogProperties { ("outer", 1) }))
        using (logger.BeginScope(new LogProperties { ("inner", 2) }))
        {
            var builder = new LogMessageBuilder(logger, LogLevel.Error, new LogEventId(-7, "Évt"), new InvalidOperationException("boom"), "Disk {path}");
            builder.AppendLiteral("Disk ");
            builder.AppendProperty("path", "/mnt/é😀");
            builder.AddProperty("free", 12);
            builder.AddProperty("ratio", 0.5);
            builder.AddProperty("ok", false);
            builder.AddProperty("none", (string?)null);
            builder.Log();
        }
    }

    private static byte[] Encode(Action<Logger> log)
    {
        var writer = new RecordWriter();
        Run(writer, log);
        return writer.Records.Single();
    }

    private static void Run(LogWriter writer, Action<Logger> log)
    {
        Start(writer, isAsync: false, static config => config.IncludeMonotonicTime = true);
        log(LogManager.GetLogger("Tests.Record"));
        LogManager.Shutdown();
    }

    private static void Start(LogWriter writer, bool isAsync, Action<LogManagerConfig>? configure = null)
    {
        LogManager.Shutdown();
        var config = new LogManagerConfig { ThrowOnWriterError = !isAsync, RootLogger = { MinimumLevel = LogLevel.Trace, Writers = { writer } } };
        configure?.Invoke(config);
        if (isAsync)
        {
            LogManager.InitializeForAsync(config);
        }
        else
        {
            LogManager.Initialize(config);
        }
    }

    private static string GetString(ReadOnlySpan<byte> utf8Text) => Encoding.UTF8.GetString(utf8Text);

    private static string Describe(LogRecordProperties properties)
    {
        var list = new List<string>();
        foreach (var property in properties)
        {
            list.Add($"{GetString(property.Name)}={GetString(property.Value)}:{property.Kind}");
        }

        return string.Join(' ', list);
    }

    private static string Describe(LogRecordScopes scopes)
    {
        var list = new List<string>();
        foreach (var scope in scopes)
        {
            list.Add(Describe(scope));
        }

        return string.Join(" | ", list);
    }

    private sealed class ActionWriter(ActionWriter.LogAction action) : LogWriter
    {
        public delegate void LogAction(LogMessage message);

        protected override void Log(LogMessage logMessage) => action(logMessage);
    }

    private sealed class RecordWriter : LogWriter
    {
        public List<byte[]> Records { get; } = [];

        protected override void Log(LogMessage logMessage)
        {
            var buffer = new byte[LogRecord.GetMaxEncodedSize(logMessage)];
            Assert.IsTrue(LogRecord.TryEncode(logMessage, buffer, out var bytesWritten));
            Records.Add(buffer[..bytesWritten]);
        }
    }

    private sealed class EncodingWriter : LogWriter
    {
        private readonly byte[] _buffer = new byte[4096];

        protected override void Log(LogMessage logMessage) => LogRecord.TryEncode(logMessage, _buffer, out _);
    }
}
