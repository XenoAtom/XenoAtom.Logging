// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using XenoAtom.Logging.Formatters;
using XenoAtom.Logging.Writers;
using XenoAtom.Terminal.Backends;

namespace XenoAtom.Logging.Tests;

public partial class LogRecordTests
{
    [TestMethod]
    [DataRow(LogPropertyKind.Integer, "")]
    [DataRow(LogPropertyKind.Integer, "-")]
    [DataRow(LogPropertyKind.Integer, "01")]
    [DataRow(LogPropertyKind.Integer, "1.5")]
    [DataRow(LogPropertyKind.Integer, "not a number")]
    [DataRow(LogPropertyKind.Decimal, "+1")]
    [DataRow(LogPropertyKind.Decimal, "1.")]
    [DataRow(LogPropertyKind.FloatingPoint, "")]
    [DataRow(LogPropertyKind.FloatingPoint, "1e+")]
    [DataRow(LogPropertyKind.Boolean, "no")]
    [DataRow(LogPropertyKind.Null, "value")]
    public void Read_RejectsInvalidTypedValues(LogPropertyKind kind, string value)
    {
        foreach (var inScope in new[] { false, true })
        {
            var bytes = Encode(logger =>
            {
                using var properties = new LogProperties();
                properties.AddText("value", value, kind);
                if (inScope)
                {
                    using var scope = logger.BeginScope(properties);
                    logger.Info("text");
                }
                else
                {
                    logger.Info(properties, "text");
                }
            });

            Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(bytes, out _, out var consumed), $"Scope: {inScope}");
            Assert.AreEqual(0, consumed);
        }
    }

    [TestMethod]
    [DataRow(0)] // Logger
    [DataRow(1)] // Event
    [DataRow(2)] // Thread
    [DataRow(3)] // Template
    [DataRow(4)] // Text
    [DataRow(7)] // Exception
    public void Read_RejectsInvalidUtf8InEveryTextSection(int section)
    {
        byte[][] invalidTexts = [[0xFF], [0xC0, 0x80], [0xED, 0xA0, 0x80], [0xF0, 0x9F], [0xF4, 0x90, 0x80, 0x80]];
        foreach (var invalidText in invalidTexts)
        {
            var sections = EmptySections();
            sections[section] = invalidText;
            Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(CreateRecord(sections), out _, out var consumed));
            Assert.AreEqual(0, consumed);
        }
    }

    [TestMethod]
    [DataRow(false, false)]
    [DataRow(false, true)]
    [DataRow(true, false)]
    [DataRow(true, true)]
    public void Read_RejectsInvalidUtf8InProperties(bool inScope, bool inName)
    {
        var sections = EmptySections();
        var property = new byte[LogRecordEncoding.PropertyHeaderSize + 1];
        LogRecordEncoding.WritePropertyHeader(property, inName ? 1 : 0, inName ? 0 : 1, LogPropertyKind.Text);
        property[^1] = 0xFF;
        if (inScope)
        {
            sections[6] = new byte[LogRecordEncoding.ScopeHeaderSize + property.Length];
            LogRecordEncoding.WriteScopeHeader(sections[6], property.Length, 1);
            property.CopyTo(sections[6], LogRecordEncoding.ScopeHeaderSize);
        }
        else
        {
            sections[5] = property;
        }

        var bytes = CreateRecord(sections, inScope ? 0 : 1, inScope ? 1 : 0);
        Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(bytes, out _, out _));
    }

    [TestMethod]
    [DataRow(4, 2, 6)] // Unsupported version, before the rest of the header arrives
    [DataRow(6, 79, 8)] // Invalid header size
    [DataRow(10, 257, 80)] // Too many scopes
    [DataRow(44, -1, 80)] // Negative property count
    [DataRow(48, int.MaxValue, 80)] // A section cannot fit in the advertised record
    [DataRow(52, -1, 80)] // Negative section length
    public void Read_RejectsInvalidHeadersBeforeWaitingForTheBody(int offset, int value, int available)
    {
        var bytes = CreateRecord(EmptySections());
        BinaryPrimitives.WriteInt32LittleEndian(bytes, 4096);
        if (offset < 12)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(offset), (ushort)value);
        }
        else
        {
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(offset), value);
        }

        Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(bytes.AsSpan(0, available), out _, out var consumed));
        Assert.AreEqual(0, consumed);
    }

    [TestMethod]
    public void Dispatch_PreservesTruncationWhenRecordedAgain()
    {
        byte[] bytes = [];
        Run(new ActionWriter(message =>
        {
            var buffer = new byte[LogRecord.MinimumSize + 24];
            Assert.IsTrue(LogRecord.TryEncodeTruncated(message, buffer, out var length));
            bytes = buffer[..length];
        }), logger => logger.Info(new string('x', 100)));

        Assert.AreEqual(OperationStatus.Done, LogRecord.Read(bytes, out var record, out _));
        Assert.IsTrue(record.IsTruncated);
        var writer = new RecordWriter();
        Start(writer, isAsync: false);
        Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));

        Assert.AreEqual(OperationStatus.Done, LogRecord.Read(writer.Records.Single(), out var replay, out _));
        Assert.IsTrue(replay.IsTruncated);
        Assert.IsTrue(record.Text.SequenceEqual(replay.Text));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Dispatch_ReturnsItsRentalWhenInitializationFails(bool isAsync)
    {
        var bytes = Encode(logger => logger.Info("text"));
        Start(new EncodingWriter(), isAsync);
        var logger = LogManager.GetLogger("Received");
        var thread = LogThreadState.Current;
        var pool = isAsync ? GetPool(GetWorker((LogMessageAsyncProcessor)logger.State!.Processor)) : null;
        var expected = pool is null ? thread.RentMessage() : pool.Rent();
        Return(expected);

        // Fault injection, without exhausting memory: make the trusted properties fail while being copied.
        var properties = new LogProperties();
        GetPropertyByteCount(ref properties) = 1;
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
        {
            LogRecord.Read(bytes, out var record, out _);
            logger.Dispatch(record, properties);
        });

        var actual = pool is null ? thread.RentMessage() : pool.Rent();
        try
        {
            Assert.AreSame(expected, actual);
            Assert.AreEqual(0, actual.Text.Length);
            Assert.AreEqual(0, actual.Properties.Count);
            Assert.IsNull(actual.Scope);
        }
        finally
        {
            Return(actual);
        }

        void Return(LogMessageInternal message)
        {
            if (pool is null) thread.ReturnMessage(message);
            else pool.Return(message);
        }
    }

    [TestMethod]
    public void Encode_MaximumSizeOnlyIncludesEncodableScopes()
    {
        var checkedSize = false;
        Run(new ActionWriter(message =>
        {
            var maximum = LogRecord.GetMaxEncodedSize(message);
            var expected = LogRecord.MinimumSize + 3 * (message.LoggerName.Length + message.ThreadName.Length + message.Text.Length) +
                           LogRecordEncoding.MaxScopeCount * LogRecordEncoding.ScopeHeaderSize;
            Assert.AreEqual(expected, maximum);
            checkedSize = true;
        }), logger =>
        {
            var scopes = new Stack<LogBeginScope>();
            try
            {
                for (var i = 0; i < 300; i++) scopes.Push(logger.BeginScope(default));
                logger.Info("text");
            }
            finally
            {
                while (scopes.TryPop(out var scope)) scope.Dispose();
            }
        });
        Assert.IsTrue(checkedSize);
    }

    [TestMethod]
    public void Encode_DoesNotFormatAnExceptionAfterTheBufferIsFull()
    {
        var exception = new EmptyTextException();
        Run(new ActionWriter(message =>
        {
            Span<byte> bytes = stackalloc byte[LogRecord.MinimumSize];
            Assert.IsFalse(LogRecord.TryEncode(message, bytes, out _));
            Assert.IsTrue(LogRecord.TryEncodeTruncated(message, bytes, out _));
        }), logger => logger.Error(exception, "text"));

        Assert.AreEqual(0, exception.FormatCalls);
    }

    [TestMethod]
    public void Dispatch_DistinguishesEmptyOptionalTextFromMissingText()
    {
        var bytes = Encode(logger =>
        {
            var builder = new LogMessageBuilder(logger, LogLevel.Info, new LogEventId(0, ""), new EmptyTextException(), "");
            builder.AppendLiteral("text");
            builder.Log();
        });
        var checkedMessage = false;
        Start(new ActionWriter(message =>
        {
            Assert.AreEqual("", message.EventId.Name);
            Assert.IsFalse(message.EventId.IsEmpty);
            Assert.AreEqual("", message.MessageTemplate);
            Assert.AreEqual("", message.ExceptionText);
            checkedMessage = true;
        }), isAsync: false);
        LogRecord.Read(bytes, out var record, out _);
        Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
        Assert.IsTrue(checkedMessage);
    }

    [TestMethod]
    public void Dispatch_MarkupRecordToJsonStreamKeepsJsonIntact()
    {
        var bytes = Encode(logger =>
        {
            using var properties = new LogProperties { ("value", "[literal]") };
            logger.InfoMarkup(properties, "[green]text[/]");
        });
        using var stream = new MemoryStream();
        Start(new StreamLogWriter(stream) { Formatter = JsonLogFormatter.Instance }, isAsync: false);
        LogRecord.Read(bytes, out var record, out _);
        Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
        LogManager.Shutdown();

        using var document = JsonDocument.Parse(stream.ToArray());
        Assert.AreEqual("text", document.RootElement.GetProperty("message").GetString());
        Assert.AreEqual("[literal]", document.RootElement.GetProperty("properties")[0].GetProperty("value").GetString());
    }

    [TestMethod]
    public void Dispatch_MarkupRecordToJsonFileKeepsJsonIntact()
    {
        var bytes = Encode(logger =>
        {
            using var properties = new LogProperties { ("value", "text") };
            logger.InfoMarkup(properties, "[green]text[/]");
        });
        var directory = Path.Combine(Path.GetTempPath(), "XenoAtom.Logging.Tests", Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "record.jsonl");
        try
        {
            Start(new JsonFileLogWriter(path), isAsync: false);
            LogRecord.Read(bytes, out var record, out _);
            Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
            LogManager.Shutdown();

            using var document = JsonDocument.Parse(File.ReadAllText(path));
            Assert.AreEqual("text", document.RootElement.GetProperty("message").GetString());
            Assert.AreEqual(JsonValueKind.Array, document.RootElement.GetProperty("properties").ValueKind);
        }
        finally
        {
            LogManager.Shutdown();
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Dispatch_TerminalTreatsRecordMarkupAsLiteralByDefault(bool richFormatting)
    {
        var bytes = Encode(logger => logger.InfoMarkup("[green]text[/]"));
        var backend = new InMemoryTerminalBackend();
        using var terminal = global::XenoAtom.Terminal.Terminal.Open(backend, force: true);
        try
        {
            Start(new TerminalLogWriter(global::XenoAtom.Terminal.Terminal.Instance) { EnableRichFormatting = richFormatting }, isAsync: false);
            LogRecord.Read(bytes, out var record, out _);
            Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
            Assert.Contains("[green]text[/]", backend.GetOutText());
        }
        finally
        {
            LogManager.Shutdown();
            global::XenoAtom.Terminal.Terminal.Close();
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Dispatch_TerminalEscapesRecordControls(bool richFormatting)
    {
        var bytes = Encode(logger => logger.Info("one\rtwo\u001b\u009b\0\r\nnext\tcolumn"));
        var backend = new InMemoryTerminalBackend();
        using var terminal = global::XenoAtom.Terminal.Terminal.Open(backend, force: true);
        try
        {
            Start(new TerminalLogWriter(global::XenoAtom.Terminal.Terminal.Instance) { EnableRichFormatting = richFormatting }, isAsync: false);
            LogRecord.Read(bytes, out var record, out _);
            Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
            var text = backend.GetOutText();
            Assert.Contains(@"one\u000dtwo\u001b\u009b\u0000", text);
            Assert.DoesNotContain(@"\u000a", text);
            Assert.DoesNotContain(@"\u0009", text);
        }
        finally
        {
            LogManager.Shutdown();
            global::XenoAtom.Terminal.Terminal.Close();
        }
    }

    [TestMethod]
    public void Dispatch_BehindAnAsyncWriter_KeepsTheOriginOfTheMessage()
    {
        byte[] bytes = [];
        Run(new ActionWriter(message =>
        {
            var buffer = new byte[LogRecord.MinimumSize + 24];
            Assert.IsTrue(LogRecord.TryEncodeTruncated(message, buffer, out var length));
            bytes = buffer[..length];
        }), logger => logger.InfoMarkup("[red]" + new string('x', 100)));

        var isFromRecord = false;
        var isTruncated = false;
        Start(new AsyncLogWriter(new ActionWriter(message =>
        {
            isFromRecord = message.IsFromRecord;
            isTruncated = message.IsTruncated;
        })), isAsync: false);
        LogRecord.Read(bytes, out var record, out _);
        Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
        Assert.IsTrue(LogManager.Shutdown().IsComplete);
        Assert.IsTrue(isFromRecord);
        Assert.IsTrue(isTruncated);
    }

    [TestMethod]
    public void Dispatch_IncompleteMarkupDoesNotLoseTheMessage()
    {
        var bytes = Encode(logger => logger.InfoMarkup("message [green"));
        var backend = new InMemoryTerminalBackend();
        using var terminal = global::XenoAtom.Terminal.Terminal.Open(backend, force: true);
        try
        {
            Start(new TerminalLogWriter(global::XenoAtom.Terminal.Terminal.Instance), isAsync: false);
            LogRecord.Read(bytes, out var record, out _);
            Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
            Assert.Contains("message [green", backend.GetOutText());
        }
        finally
        {
            LogManager.Shutdown();
            global::XenoAtom.Terminal.Terminal.Close();
        }
    }

    private static byte[][] EmptySections() => [[], [], [], [], [], [], [], []];

    private sealed class EmptyTextException : Exception
    {
        public int FormatCalls { get; private set; }

        public override string ToString()
        {
            FormatCalls++;
            return "";
        }
    }

    private static byte[] CreateRecord(byte[][] sections, int propertyCount = 0, int scopeCount = 0)
    {
        var bytes = new byte[LogRecord.MinimumSize + sections.Sum(x => x.Length)];
        BinaryPrimitives.WriteInt32LittleEndian(bytes, bytes.Length);
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(4), LogRecord.CurrentVersion);
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(6), LogRecord.MinimumSize);
        bytes[8] = (byte)LogLevel.Info;
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(10), (ushort)scopeCount);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(44), propertyCount);
        var offset = LogRecord.MinimumSize;
        for (var i = 0; i < sections.Length; i++)
        {
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(48 + sizeof(int) * i), sections[i].Length);
            sections[i].CopyTo(bytes, offset);
            offset += sections[i].Length;
        }

        return bytes;
    }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_byteCount")]
    private static extern ref int GetPropertyByteCount(ref LogProperties properties);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_worker")]
    private static extern ref LogMessageQueueWorker GetWorker(LogMessageAsyncProcessor processor);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_pool")]
    private static extern ref LogMessageInternalPool GetPool(LogMessageQueueWorker worker);
}
