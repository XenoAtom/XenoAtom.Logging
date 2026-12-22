// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using XenoAtom.Logging.Writers;
using XenoLogger = XenoAtom.Logging.Logger;
using XenoLogLevel = XenoAtom.Logging.LogLevel;
using XenoLogManager = XenoAtom.Logging.LogManager;

namespace XenoAtom.Logging.Benchmark;

/// <summary>
/// Encodes messages to records, reads them and dispatches them.
/// </summary>
[MemoryDiagnoser]
public class LogRecordBenchmarks
{
    private XenoLogger _logger = null!;
    private byte[] _record = null!;

    [GlobalSetup(Targets = [nameof(LogAndEncode)])]
    public void SetupEncoding() => Initialize(new EncodingWriter());

    [GlobalSetup(Targets = [nameof(MemoryWriter)])]
    public void SetupMemoryWriter() => Initialize(new MemoryLogWriter());

    [GlobalSetup(Targets = [nameof(AsyncWriter)])]
    public void SetupAsyncWriter()
        => Initialize(new AsyncLogWriter(new NullWriter(), new AsyncLogWriterOptions { OverflowMode = LoggerOverflowMode.Block }));

    [GlobalSetup(Targets = [nameof(Read), nameof(Dispatch)])]
    public void SetupReading()
    {
        var writer = new EncodingWriter();
        Initialize(writer);
        LogMessage();
        _record = writer.LastRecord.ToArray();
        XenoLogManager.Shutdown();
        Initialize(new NullWriter());
    }

    [GlobalCleanup]
    public void Cleanup() => XenoLogManager.Shutdown();

    [Benchmark]
    [BenchmarkCategory("CoreRecord")]
    public void LogAndEncode() => LogMessage();

    [Benchmark]
    [BenchmarkCategory("CoreRecord")]
    public void MemoryWriter() => LogMessage();

    [Benchmark]
    [BenchmarkCategory("CoreRecord")]
    public void AsyncWriter() => LogMessage();

    [Benchmark]
    [BenchmarkCategory("CoreRecord")]
    public int Read()
    {
        LogRecord.Read(_record, out var record, out _);
        var length = record.Text.Length;
        foreach (var property in record.Properties)
        {
            length += property.Value.Length;
        }

        return length;
    }

    [Benchmark]
    [BenchmarkCategory("CoreRecord")]
    public bool Dispatch()
    {
        LogRecord.Read(_record, out var record, out _);
        return _logger.Dispatch(record);
    }

    private void Initialize(LogWriter writer)
    {
        XenoLogManager.Shutdown();
        XenoLogManager.Initialize(new LogManagerConfig { RootLogger = { MinimumLevel = XenoLogLevel.Info, Writers = { writer } } });
        _logger = XenoLogManager.GetLogger("Bench.Records");
    }

    private void LogMessage()
    {
        using var properties = new LogProperties { ("orderId", 42), ("user", "anna") };
        _logger.Info(properties, "Order processed by the first available worker");
    }

    private sealed class EncodingWriter : LogWriter
    {
        private readonly byte[] _buffer = new byte[4096];
        private int _length;

        public ReadOnlySpan<byte> LastRecord => _buffer.AsSpan(0, _length);

        protected override void Log(LogMessage logMessage) => LogRecord.TryEncode(logMessage, _buffer, out _length);
    }

    private sealed class NullWriter : LogWriter
    {
        protected override void Log(LogMessage logMessage)
        {
        }
    }
}
