// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using XenoAtom.Logging.Formatters;
using XenoAtom.Logging.Helpers;
using XenoAtom.Logging.Writers;
using XenoAtom.Terminal.Backends;

namespace XenoAtom.Logging.Tests;

public partial class LogRecordTests
{
    [TestMethod]
    public void Read_EnforcesTheSizeLimitFromThePrefix()
    {
        var prefix = new byte[sizeof(int)];
        BinaryPrimitives.WriteInt32LittleEndian(prefix, int.MaxValue);
        Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(prefix, 65536, out var record, out var consumed));
        Assert.IsTrue(record.Bytes.IsEmpty);
        Assert.AreEqual(0, consumed);
        Assert.AreEqual(OperationStatus.NeedMoreData, LogRecord.Read(prefix, out _, out _));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => LogRecord.Read(prefix, LogRecord.MinimumSize - 1, out _, out _));
    }

    [TestMethod]
    public void Read_AcceptsUnalignedConcatenatedRecordsWithinTheLimit()
    {
        var bytes = Encode(logger => logger.Info("text"));
        var buffer = new byte[1 + 2 * bytes.Length];
        bytes.CopyTo(buffer, 1);
        bytes.CopyTo(buffer, 1 + bytes.Length);
        var source = buffer.AsSpan(1);
        for (var i = 0; i < 2; i++)
        {
            Assert.AreEqual(OperationStatus.Done, LogRecord.Read(source, bytes.Length, out var record, out var consumed));
            Assert.AreEqual(bytes.Length, consumed);
            Assert.IsTrue(record.Bytes.SequenceEqual(bytes));
            source = source[consumed..];
        }

        Assert.IsTrue(source.IsEmpty);
    }

    [TestMethod]
    public void Encode_ReplacesInvalidUtf16InAllFields()
    {
        const string invalid = "a\uD800b\uDC00c😀";
        const string replaced = "a\uFFFDb\uFFFDc😀";
        var bytes = Encode(logger =>
        {
            using var properties = new LogProperties { (invalid, invalid) };
            using var scope = logger.BeginScope(properties);
            var builder = new LogMessageBuilder(logger, LogLevel.Info, new LogEventId(1, invalid), new TextException(invalid), invalid);
            builder.AppendLiteral(invalid);
            builder.AddProperty(invalid, invalid);
            builder.Log();
        });

        Assert.AreEqual(OperationStatus.Done, LogRecord.Read(bytes, out var record, out _));
        Assert.AreEqual(replaced, GetString(record.EventName));
        Assert.AreEqual(replaced, GetString(record.MessageTemplate));
        Assert.AreEqual(replaced, GetString(record.Text));
        Assert.AreEqual(replaced, GetString(record.ExceptionText));
        Assert.IsFalse(record.IsTruncated);
        Assert.IsTrue(record.Properties.TryGetProperty(Encoding.UTF8.GetBytes(replaced), out var property));
        Assert.AreEqual(replaced, GetString(property.Value));
        foreach (var properties in record.Scopes)
        {
            Assert.IsTrue(properties.TryGetProperty(Encoding.UTF8.GetBytes(replaced), out var scoped));
            Assert.AreEqual(replaced, GetString(scoped.Value));
        }
    }

    [TestMethod]
    public void Dispatch_RoundtripsAllPropertyKindsAndLargeText()
    {
        var text = new string('é', 1024 * 1024) + "😀";
        var bytes = Encode(logger =>
        {
            using var properties = new LogProperties
            {
                ("text", "é😀"), ("null", (string?)null), ("boolean", true), ("integer", UInt128.MaxValue),
                ("floating", double.MaxValue), ("negative", double.MinValue), ("nan", double.NaN),
                ("infinity", double.PositiveInfinity), ("negativeInfinity", double.NegativeInfinity),
                ("decimal", decimal.MinValue), ("dateTime", DateTimeOffset.MaxValue), ("date", DateOnly.MaxValue),
                ("time", TimeOnly.MaxValue), ("duration", TimeSpan.MinValue), ("guid", Guid.Empty),
                ("longValue", new string('9', 300))
            };
            logger.Info(properties, text);
        });
        Assert.AreEqual(OperationStatus.Done, LogRecord.Read(bytes, out var record, out _));
        Assert.AreEqual(text, GetString(record.Text));
        Assert.IsTrue(record.Properties.TryGetProperty("integer"u8, out var integer));
        Assert.IsTrue(integer.TryGetValue<UInt128>(out var value));
        Assert.AreEqual(UInt128.MaxValue, value);
        Assert.IsTrue(record.Properties.TryGetProperty("longValue"u8, out var longValue));
        Assert.IsFalse(longValue.TryGetValue<int>(out _));

        var writer = new RecordWriter();
        Start(writer, isAsync: false);
        Assert.IsTrue(LogManager.Dispatch(record));
        CollectionAssert.AreEqual(bytes, writer.Records.Single());
        LogManager.Shutdown();

        using var stream = new MemoryStream();
        Start(new StreamLogWriter(stream) { Formatter = JsonLogFormatter.Instance }, isAsync: false);
        Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
        LogManager.Shutdown();
        using var document = JsonDocument.Parse(stream.ToArray());
        Assert.AreEqual(text, document.RootElement.GetProperty("message").GetString());
        Assert.AreEqual(16, document.RootElement.GetProperty("properties").GetArrayLength());
    }

    [TestMethod]
    public void Dispatch_PreservesScalarExtremesAndNoMonotonicTime()
    {
        foreach (var ticks in new[] { DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks })
        {
            var sections = EmptySections();
            sections[0] = "Received"u8.ToArray();
            var bytes = CreateRecord(sections);
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(12), int.MinValue);
            BinaryPrimitives.WriteInt64LittleEndian(bytes.AsSpan(16), long.MaxValue);
            BinaryPrimitives.WriteInt64LittleEndian(bytes.AsSpan(24), ticks);
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(40), int.MinValue);
            var writer = new RecordWriter();
            Start(writer, isAsync: false);
            Assert.AreEqual(OperationStatus.Done, LogRecord.Read(bytes, out var record, out _));
            Assert.IsNull(record.MonotonicTime);
            Assert.IsFalse(record.HasEventName);
            Assert.IsFalse(record.HasMessageTemplate);
            Assert.IsFalse(record.HasExceptionText);
            Assert.IsTrue(LogManager.Dispatch(record));
            CollectionAssert.AreEqual(bytes, writer.Records.Single());
        }
    }

    [TestMethod]
    public void Read_RejectsOverflowingPropertyLengthsAndMismatchedCounts()
    {
        var sections = EmptySections();
        sections[5] = new byte[LogRecordEncoding.PropertyHeaderSize];
        foreach (var length in new[] { int.MinValue, -1, int.MaxValue })
        {
            foreach (var field in new[] { 1, 5 })
            {
                sections[5].AsSpan().Clear();
                BinaryPrimitives.WriteInt32LittleEndian(sections[5].AsSpan(field), length);
                Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(CreateRecord(sections, 1), out _, out _));
            }
        }

        sections[5].AsSpan().Clear();
        Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(CreateRecord(sections), out _, out _));
        Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(CreateRecord(sections, int.MaxValue), out _, out _));
        sections[6] = new byte[LogRecordEncoding.ScopeHeaderSize];
        BinaryPrimitives.WriteInt32LittleEndian(sections[6].AsSpan(4), -1);
        Assert.AreEqual(OperationStatus.InvalidData, LogRecord.Read(CreateRecord(sections, 1, 1), out _, out _));
    }

    [TestMethod]
    public void Read_TreatsFuturePropertyKindsAsText()
    {
        var sections = EmptySections();
        sections[5] = new byte[LogRecordEncoding.PropertyHeaderSize + 1];
        LogRecordEncoding.WritePropertyHeader(sections[5], 0, 1, (LogPropertyKind)255);
        sections[5][^1] = (byte)'x';
        Assert.AreEqual(OperationStatus.Done, LogRecord.Read(CreateRecord(sections, 1), out var record, out _));
        Assert.IsTrue(record.Properties.TryGetProperty(default, out var property));
        Assert.AreEqual(LogPropertyKind.Text, property.Kind);
        Assert.AreEqual("x", GetString(property.Value));
    }

    [TestMethod]
    public void Dispatch_EveryTruncationSizeReachesJson()
    {
        var records = new List<byte[]>();
        Run(new ActionWriter(message =>
        {
            var buffer = new byte[LogRecord.GetMaxEncodedSize(message)];
            Assert.IsTrue(LogRecord.TryEncode(message, buffer, out var size));
            for (var length = LogRecord.MinimumSize; length <= size; length++)
            {
                Assert.IsTrue(LogRecord.TryEncodeTruncated(message, buffer.AsSpan(0, length), out var written));
                records.Add(buffer[..written]);
            }
        }), LogCompleteMessage);

        using var stream = new MemoryStream();
        Start(new StreamLogWriter(stream) { Formatter = JsonLogFormatter.Instance }, isAsync: false);
        foreach (var bytes in records)
        {
            Assert.AreEqual(OperationStatus.Done, LogRecord.Read(bytes, out var record, out _));
            Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
        }

        LogManager.Shutdown();
        var lines = Encoding.UTF8.GetString(stream.ToArray()).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.AreEqual(records.Count, lines.Length);
        foreach (var line in lines)
        {
            using var document = JsonDocument.Parse(line);
            Assert.AreEqual("Received", document.RootElement.GetProperty("logger").GetString());
        }
    }

    [TestMethod]
    public void Dispatch_WriterFailureDoesNotReturnTheRentalTwice()
    {
        var bytes = Encode(logger => logger.Info("text"));
        Start(new ActionWriter(_ => throw new IOException("writer failure")), isAsync: false);
        var thread = LogThreadState.Current;
        var expected = thread.RentMessage();
        thread.ReturnMessage(expected);
        Assert.ThrowsExactly<IOException>(() =>
        {
            LogRecord.Read(bytes, out var record, out _);
            LogManager.GetLogger("Received").Dispatch(record);
        });
        var first = thread.RentMessage();
        var second = thread.RentMessage();
        try
        {
            Assert.AreSame(expected, first);
            Assert.AreNotSame(first, second);
        }
        finally
        {
            thread.ReturnMessage(first);
            thread.ReturnMessage(second);
        }
    }

    [TestMethod]
    public void Dispatch_FailingGrowingFormatterDoesNotReturnItsBufferTwice()
    {
        var bytes = Encode(logger => logger.Info("text"));
        using var stream = new MemoryStream();
        Start(new StreamLogWriter(stream) { Formatter = new ThrowAfterGrowthFormatter() }, isAsync: false);
        Assert.ThrowsExactly<IOException>(() =>
        {
            LogRecord.Read(bytes, out var record, out _);
            LogManager.GetLogger("Received").Dispatch(record);
        });

        var first = ArrayPool<byte>.Shared.Rent(LogFormatterBuffer.DefaultFormatterBufferSize);
        var second = ArrayPool<byte>.Shared.Rent(LogFormatterBuffer.DefaultFormatterBufferSize);
        try
        {
            Assert.AreNotSame(first, second, "A failed formatter returned the same buffer twice.");
        }
        finally
        {
            if (!ReferenceEquals(first, second)) ArrayPool<byte>.Shared.Return(second);
            ArrayPool<byte>.Shared.Return(first);
        }
    }

    [TestMethod]
    public void Dispatch_TrustedRecordMarkupCanBeEnabledExplicitly()
    {
        var bytes = Encode(logger => logger.InfoMarkup("[green]text[/]"));
        var backend = new InMemoryTerminalBackend();
        using var terminal = global::XenoAtom.Terminal.Terminal.Open(backend, force: true);
        try
        {
            Start(new TerminalLogWriter(global::XenoAtom.Terminal.Terminal.Instance) { TrustRecordText = true }, isAsync: false);
            LogRecord.Read(bytes, out var record, out _);
            Assert.IsTrue(LogManager.GetLogger("Received").Dispatch(record));
            Assert.Contains("text", backend.GetOutText());
            Assert.DoesNotContain("[green]", backend.GetOutText());
        }
        finally
        {
            LogManager.Shutdown();
            global::XenoAtom.Terminal.Terminal.Close();
        }
    }

    private sealed class TextException(string text) : Exception
    {
        public override string ToString() => text;
    }

    private sealed record ThrowAfterGrowthFormatter : LogFormatter
    {
        public override bool TryFormat(LogMessage logMessage, Span<char> destination, out int charsWritten, ref LogMessageFormatSegments segments)
        {
            charsWritten = 0;
            if (destination.Length <= LogFormatterBuffer.DefaultFormatterBufferSize / sizeof(char)) return false;
            throw new IOException("formatter failure after growth");
        }
    }
}
