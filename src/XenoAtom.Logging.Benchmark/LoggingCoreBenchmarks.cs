using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

using XenoLogLevel = XenoAtom.Logging.LogLevel;
using XenoLogManager = XenoAtom.Logging.LogManager;

namespace XenoAtom.Logging.Benchmark;

/// <summary>
/// Measures the cost of a log call of XenoAtom.Logging alone, to compare versions of the library.
/// </summary>
[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class LoggingCoreSyncBenchmarks
{
    private Logger _logger = null!;
    private Logger _disabledLogger = null!;
    private LogBeginScope _scope;
    private int _value = 1357;

    [GlobalSetup(Targets = [nameof(Disabled), nameof(Text), nameof(Interpolated), nameof(Properties), nameof(BeginScope), nameof(Generated)])]
    public void Setup() => Initialize(writerCount: 1);

    [GlobalSetup(Target = nameof(ThreeWriters))]
    public void SetupThreeWriters() => Initialize(writerCount: 3);

    [GlobalSetup(Target = nameof(InScope))]
    public void SetupScope()
    {
        Initialize(writerCount: 1);
        _scope = _logger.BeginScope(new LogProperties { ("requestId", 42), ("user", "anna") });
    }

    [GlobalCleanup(Target = nameof(InScope))]
    public void CleanupScope()
    {
        _scope.Dispose();
        XenoLogManager.Shutdown();
    }

    [GlobalCleanup]
    public void Cleanup() => XenoLogManager.Shutdown();

    [Benchmark]
    [BenchmarkCategory("CoreSync")]
    public void Disabled() => _disabledLogger.Info($"Order {_value} processed in {12.5} ms");

    [Benchmark]
    [BenchmarkCategory("CoreSync")]
    public void Text() => _logger.Info("Order processed");

    [Benchmark]
    [BenchmarkCategory("CoreSync")]
    public void Interpolated() => _logger.Info($"Order {_value} processed in {12.5} ms");

    [Benchmark]
    [BenchmarkCategory("CoreSync")]
    public void Properties()
    {
        using var properties = new LogProperties { ("orderId", _value), ("user", "anna") };
        _logger.Info(properties, "Order processed");
    }

    [Benchmark]
    [BenchmarkCategory("CoreSync")]
    public void BeginScope()
    {
        using var properties = new LogProperties { ("orderId", _value), ("user", "anna") };
        using (_logger.BeginScope(properties))
        {
        }
    }

    [Benchmark]
    [BenchmarkCategory("CoreSync")]
    public void InScope() => _logger.Info("Order processed");

    [Benchmark]
    [BenchmarkCategory("CoreSync")]
    public void Generated() => XenoGeneratedSyncLog.PriorityItemProcessed(_logger, _value);

    [Benchmark]
    [BenchmarkCategory("CoreSync")]
    public void ThreeWriters() => _logger.Info("Order processed");

    private void Initialize(int writerCount)
    {
        XenoLogManager.Shutdown();
        var config = new LogManagerConfig { RootLogger = { MinimumLevel = XenoLogLevel.Info } };
        for (var i = 0; i < writerCount; i++)
        {
            config.RootLogger.Writers.Add(new LengthWriter());
        }

        config.Loggers.Add("Bench.Disabled", XenoLogLevel.Error);
        XenoLogManager.Initialize(config);
        _logger = XenoLogManager.GetLogger("Bench.Enabled");
        _disabledLogger = XenoLogManager.GetLogger("Bench.Disabled");
    }
}

/// <summary>
/// Measures the throughput of several threads that log at the same time. The time is per message, for all threads together.
/// </summary>
/// <remarks>
/// The asynchronous benchmarks end once the writer received all messages, so they include the work of the background thread.
/// </remarks>
[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class LoggingCoreThroughputBenchmarks
{
    private const int MessageCount = 1 << 18;

    private readonly LengthWriter _writer = new();
    private Logger _logger = null!;
    private Worker[] _workers = null!;

    [Params(1, 8)]
    public int ThreadCount { get; set; }

    [GlobalSetup(Target = nameof(Sync))]
    public void SetupSync() => Initialize(isAsync: false, LoggerOverflowMode.Block, 8192);

    [GlobalSetup(Target = nameof(AsyncBlock))]
    public void SetupAsyncBlock() => Initialize(isAsync: true, LoggerOverflowMode.Block, 8192);

    // A small queue with a slow writer: nearly all messages are dropped
    [GlobalSetup(Target = nameof(AsyncDrop))]
    public void SetupAsyncDrop()
    {
        _writer.IsSlow = true;
        Initialize(isAsync: true, LoggerOverflowMode.Drop, 64);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        foreach (var worker in _workers)
        {
            worker.Dispose();
        }

        XenoLogManager.Shutdown();
    }

    [Benchmark(OperationsPerInvoke = MessageCount)]
    [BenchmarkCategory("CoreThroughput")]
    public void Sync() => RunWorkers();

    [Benchmark(OperationsPerInvoke = MessageCount)]
    [BenchmarkCategory("CoreThroughput")]
    public void AsyncBlock()
    {
        var expectedCount = _writer.Count + MessageCount;
        RunWorkers();
        var spinWait = new SpinWait();
        while (_writer.Count < expectedCount)
        {
            spinWait.SpinOnce(-1);
        }
    }

    [Benchmark(OperationsPerInvoke = MessageCount)]
    [BenchmarkCategory("CoreThroughput")]
    public void AsyncDrop() => RunWorkers();

    private void Initialize(bool isAsync, LoggerOverflowMode overflowMode, int capacity)
    {
        XenoLogManager.Shutdown();
        _writer.IsCounting = isAsync;
        var config = new LogManagerConfig
        {
            AsyncLogMessageQueueCapacity = capacity,
            RootLogger = { MinimumLevel = XenoLogLevel.Info, OverflowMode = overflowMode, Writers = { _writer } }
        };
        if (isAsync)
        {
            XenoLogManager.InitializeForAsync(config);
        }
        else
        {
            XenoLogManager.Initialize(config);
        }

        _logger = XenoLogManager.GetLogger("Bench.Throughput");
        _workers = Enumerable.Range(0, ThreadCount).Select(_ => new Worker(_logger, MessageCount / ThreadCount)).ToArray();
    }

    private void RunWorkers()
    {
        foreach (var worker in _workers)
        {
            worker.Start.Release();
        }

        foreach (var worker in _workers)
        {
            worker.Done.Wait();
        }
    }

    private sealed class Worker : IDisposable
    {
        private readonly Thread _thread;
        private volatile bool _stopping;

        public Worker(Logger logger, int messageCount)
        {
            _thread = new Thread(() =>
            {
                while (true)
                {
                    Start.Wait();
                    if (_stopping)
                    {
                        return;
                    }

                    for (var i = 0; i < messageCount; i++)
                    {
                        logger.Info($"Order {i} processed");
                    }

                    Done.Release();
                }
            }) { IsBackground = true };
            _thread.Start();
        }

        public SemaphoreSlim Start { get; } = new(0);

        public SemaphoreSlim Done { get; } = new(0);

        public void Dispose()
        {
            _stopping = true;
            Start.Release();
            _thread.Join();
        }
    }
}

/// <summary>
/// Consumes messages for as little as possible.
/// </summary>
internal sealed class LengthWriter : LogWriter
{
    [ThreadStatic]
    private static long _length;

    private long _count;

    public bool IsSlow { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to count messages. Only one thread must use the writer, as in asynchronous mode.
    /// </summary>
    public bool IsCounting { get; set; }

    public long Count => Volatile.Read(ref _count);

    protected override void Log(LogMessage logMessage)
    {
        _length += logMessage.Text.Length;
        if (IsSlow)
        {
            Thread.SpinWait(1000);
        }

        if (IsCounting)
        {
            Volatile.Write(ref _count, _count + 1);
        }
    }
}
