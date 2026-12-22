// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

/// <summary>
/// Manages logger instances and global logging configuration.
/// </summary>
/// <remarks>
/// Static operations are thread-safe. Configure <see cref="LogManagerConfig"/> on a single thread before calling
/// <see cref="Initialize(LogManagerConfig)"/> or <see cref="InitializeForAsync(LogManagerConfig)"/>.
/// </remarks>
public sealed class LogManager
{
    private static readonly ConcurrentDictionary<string, Logger> Loggers = new(StringComparer.Ordinal);

    // Protects the instance, its generation and the configuration of all loggers. No writer runs under this lock.
    private static readonly Lock Sync = new();
    private static volatile LogManager? _instance;

    private readonly LogManagerConfig _config;
    private readonly LogMessageProcessor _processor;
    private LoggerConfig[] _loggerConfigs = [];

    private LogManager(LogManagerConfig config, LogMessageProcessor processor)
    {
        _config = config;
        _processor = processor;
    }

    /// <summary>
    /// Gets a value indicating whether the log manager is initialized.
    /// </summary>
    public static bool IsInitialized => _instance is not null;

    /// <summary>
    /// Gets the logger of the messages about logging itself.
    /// </summary>
    internal static Logger InternalLogger { get; } = GetLogger("XenoAtom.Logging");

    internal static LogEventId MessagesDroppedEventId { get; } = new(1, "MessagesDropped");

    /// <summary>
    /// Initializes the logging system using the default synchronous processor.
    /// </summary>
    /// <param name="config">The logging configuration.</param>
    /// <exception cref="ArgumentNullException"><paramref name="config"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A setting of <paramref name="config"/> is out of range.</exception>
    /// <exception cref="ArgumentException">A writer configuration is invalid.</exception>
    /// <exception cref="InvalidOperationException">The manager has already been initialized.</exception>
    public static void Initialize(LogManagerConfig config) => InitializeCore(config, isAsync: false);

    /// <summary>
    /// Initializes the logging system using the asynchronous processor.
    /// </summary>
    /// <param name="config">The logging configuration.</param>
    /// <exception cref="ArgumentNullException"><paramref name="config"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A setting of <paramref name="config"/> is out of range.</exception>
    /// <exception cref="ArgumentException">A writer configuration is invalid.</exception>
    /// <exception cref="InvalidOperationException">The manager has already been initialized.</exception>
    public static void InitializeForAsync(LogManagerConfig config) => InitializeCore(config, isAsync: true);

    private static void InitializeCore(LogManagerConfig config, bool isAsync)
    {
        ArgumentNullException.ThrowIfNull(config);
        ValidateConfiguration(config);

        lock (Sync)
        {
            if (_instance is not null)
            {
                throw new InvalidOperationException("The LogManager is already initialized");
            }

            LogMessageProcessor processor;
            if (isAsync)
            {
                var asyncProcessor = new LogMessageAsyncProcessor(config);
                asyncProcessor.Start();
                processor = asyncProcessor;
            }
            else
            {
                processor = new LogMessageSyncProcessor(config);
            }

            var instance = new LogManager(config, processor);
            instance.PublishConfiguration();
            config.ApplyChangesCallback = instance.ApplyChanges;
            _instance = instance;

            if (config.FlushOnProcessExit)
            {
                AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
                AppDomain.CurrentDomain.UnhandledException += OnProcessExit;
            }
        }
    }

    /// <summary>
    /// Shuts down logging: writes the messages already logged, then flushes and disposes all writers.
    /// </summary>
    /// <returns>What could be done within <see cref="LogManagerConfig.ShutdownTimeout"/>.</returns>
    /// <remarks>
    /// Loggers remain valid: their log calls do nothing until logging is initialized again. This method does nothing if
    /// logging is not initialized.
    /// </remarks>
    public static LogShutdownResult Shutdown() => ShutdownCore(null);

    /// <summary>
    /// Shuts down logging: writes the messages already logged, then flushes and disposes all writers.
    /// </summary>
    /// <param name="timeout">
    /// The maximum time to wait for the messages already logged, or <see cref="Timeout.InfiniteTimeSpan"/>. In asynchronous mode,
    /// the messages that remain are then discarded, and the call waits a little longer for the writers to close.
    /// </param>
    /// <returns>What could be done within the timeout.</returns>
    /// <remarks>
    /// A writer that calls this method does not wait: logging stops, and the writers are closed after its own log call.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeout"/> is negative or too long.</exception>
    public static LogShutdownResult Shutdown(TimeSpan timeout)
    {
        LogDeadline.Validate(timeout, nameof(timeout));
        return ShutdownCore(timeout);
    }

    private static LogShutdownResult ShutdownCore(TimeSpan? timeout)
    {
        LogManager? instance;
        LogRetirement retirement;
        lock (Sync)
        {
            instance = _instance;
            if (instance is null)
            {
                return new LogShutdownResult(true, 0);
            }

            _instance = null;
            instance._config.ApplyChangesCallback = null;
            AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;
            AppDomain.CurrentDomain.UnhandledException -= OnProcessExit;

            foreach (var logger in Loggers.Values)
            {
                logger.Disable();
            }

            var generation = instance._processor.Generation;
            generation.Close();
            retirement = new LogRetirement(generation, generation.Writers, isFinal: true);
            instance._processor.Retire(retirement);
        }

        return instance._processor.Shutdown(retirement, timeout ?? instance._processor.ShutdownTimeout);
    }

    /// <summary>
    /// Waits until the messages already logged are written, and flushes all writers.
    /// </summary>
    /// <returns><see langword="true"/> if everything was flushed within <see cref="LogManagerConfig.ShutdownTimeout"/>.</returns>
    /// <inheritdoc cref="Flush(TimeSpan)" path="/remarks"/>
    public static bool Flush() => FlushCore(null);

    /// <summary>
    /// Waits until the messages already logged are written, and flushes all writers.
    /// </summary>
    /// <param name="timeout">The maximum time to wait, or <see cref="Timeout.InfiniteTimeSpan"/>.</param>
    /// <returns>
    /// <see langword="true"/> if everything was flushed, or if logging is not initialized; <see langword="false"/> if the timeout
    /// elapsed first, if a writer failed or if a writer called this method.
    /// </returns>
    /// <remarks>
    /// Logging continues during and after this call. In synchronous mode, the writers are flushed by the calling thread, and the
    /// timeout only applies to the writers that support it: see <see cref="LogWriter.Flush(TimeSpan)"/>.
    /// It also waits, within the timeout, for the writers that were removed from the configuration to be closed.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeout"/> is negative or too long.</exception>
    public static bool Flush(TimeSpan timeout)
    {
        LogDeadline.Validate(timeout, nameof(timeout));
        return FlushCore(timeout);
    }

    private static bool FlushCore(TimeSpan? timeout)
    {
        // A writer that is in use by this thread cannot wait for itself
        if (LogThreadState.Current.Depth > 0)
        {
            return false;
        }

        var instance = _instance;
        return instance is null || instance._processor.Flush(timeout ?? instance._processor.ShutdownTimeout);
    }

    private static void OnProcessExit(object? sender, EventArgs e) => Flush();

    /// <summary>
    /// Gets a logger for the fully qualified name of <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type used to derive the logger name.</typeparam>
    /// <returns>A logger instance.</returns>
    /// <exception cref="InvalidOperationException">The type full name is unavailable.</exception>
    public static Logger GetLogger<T>() => GetLogger(typeof(T).FullName ?? throw new InvalidOperationException("The typeof(T).FullName returned null"));

    /// <summary>
    /// Gets a logger for the specified category <paramref name="name"/>.
    /// </summary>
    /// <param name="name">The logger category name.</param>
    /// <returns>A logger instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty or whitespace.</exception>
    public static Logger GetLogger(string name)
    {
        ThrowIfNullOrWhiteSpace(name);

        if (Loggers.TryGetValue(name, out var logger))
        {
            return logger;
        }

        // Under the lock, a new logger cannot miss a configuration that is being applied
        lock (Sync)
        {
            if (!Loggers.TryGetValue(name, out logger))
            {
                logger = new Logger(name);
                if (_instance is { } instance)
                {
                    logger.Configure(instance.CreateLoggerState(logger, instance._processor.Generation, instance._loggerConfigs));
                }

                Loggers[name] = logger;
            }

            return logger;
        }
    }

    /// <summary>
    /// Gives a record to the writers of the logger that has the name written in the record.
    /// </summary>
    /// <param name="record">The record, which is copied.</param>
    /// <returns>
    /// <see langword="true"/> if the message was submitted for processing, not a guarantee of delivery to a writer;
    /// <see langword="false"/> if its level is disabled, it was rejected before submission, the record has no logger name,
    /// or logging is not initialized.
    /// </returns>
    /// <remarks>
    /// Use this method for records that this application stored. For records of another process, which could use the name of any
    /// logger or an unlimited number of names, use <see cref="Logger.Dispatch(LogRecord, LogProperties)"/>.
    /// </remarks>
    /// <exception cref="ArgumentException"><paramref name="record"/> was not read by <see cref="LogRecord.Read(ReadOnlySpan{byte}, out LogRecord, out int)"/>.</exception>
    public static bool Dispatch(LogRecord record)
    {
        record.ThrowIfDefault();
        return IsInitialized &&
               LogStringCache.GetString(record.LoggerName) is { } name &&
               !string.IsNullOrWhiteSpace(name) &&
               GetLogger(name).Dispatch(record);
    }

    /// <summary>
    /// Gets runtime diagnostics for the active log manager.
    /// </summary>
    /// <returns>The current diagnostics snapshot.</returns>
    public static LogManagerDiagnostics GetDiagnostics()
    {
        var instance = _instance;
        if (instance is null)
        {
            return LogManagerDiagnostics.Uninitialized;
        }

        var processor = instance._processor;
        var asyncProcessor = processor as LogMessageAsyncProcessor;
        return new LogManagerDiagnostics(
            true,
            processor.GetType(),
            asyncProcessor is not null,
            asyncProcessor?.QueueLength ?? 0,
            asyncProcessor?.QueueCapacity ?? 0,
            processor.DroppedCount,
            processor.Errors.Count);
    }

    /// <summary>
    /// Publishes the current configuration, then flushes and disposes the writers that were removed from it.
    /// </summary>
    private void ApplyChanges()
    {
        ValidateLoggerConfigs(_config);

        LogRetirement retirement;
        lock (Sync)
        {
            if (_instance != this)
            {
                return;
            }

            var previousGeneration = _processor.Generation;
            PublishConfiguration();
            previousGeneration.Close();

            var removedWriters = new HashSet<LogWriter>(previousGeneration.Writers, ReferenceEqualityComparer.Instance);
            removedWriters.ExceptWith(_processor.Generation.Writers);
            retirement = new LogRetirement(previousGeneration, [.. removedWriters], isFinal: false);
            _processor.Retire(retirement);
        }

        _processor.ServiceRetirements();

        // A writer that changes the configuration cannot wait for the end of its own log call
        if (retirement.Writers.Length > 0 && LogThreadState.Current.Depth == 0 && !retirement.Wait(_processor.ShutdownTimeout))
        {
            _processor.Errors.Report(null, LogErrorKind.Shutdown, new TimeoutException(
                $"The removed writers were still in use after the shutdown timeout ({_processor.ShutdownTimeout.TotalMilliseconds:0} ms). They will be closed later."));
        }
    }

    /// <summary>
    /// Computes the state of all loggers, then publishes it.
    /// </summary>
    private void PublishConfiguration()
    {
        var loggerConfigs = GetSortedLoggerConfigs();
        var writers = new HashSet<LogWriter>(ReferenceEqualityComparer.Instance);
        foreach (var loggerConfig in loggerConfigs)
        {
            foreach (var writerConfig in loggerConfig.Writers)
            {
                if (writers.Add(writerConfig.Writer))
                {
                    writerConfig.Writer.Configure(_processor);
                }
            }
        }

        var generation = new LogConfigurationGeneration(_processor, [.. writers]);
        var states = new List<(Logger Logger, ComputedLoggerState State)>(Loggers.Count);
        foreach (var logger in Loggers.Values)
        {
            states.Add((logger, CreateLoggerState(logger, generation, loggerConfigs)));
        }

        _loggerConfigs = loggerConfigs;
        foreach (var (logger, state) in states)
        {
            logger.Configure(state);
        }

        _processor.SetGeneration(generation, InternalLogger.State!.WritersPerLevel[(int)LogLevel.Warn]);
    }

    private LoggerConfig[] GetSortedLoggerConfigs()
    {
        // New loggers must use the same snapshot as existing ones, never the mutable configuration being edited.
        LoggerConfig[] loggerConfigs = [_config.RootLogger, .. _config.Loggers];
        for (var i = 0; i < loggerConfigs.Length; i++)
        {
            var source = loggerConfigs[i];
            var snapshot = new LoggerConfig(source.Name)
            {
                MinimumLevel = source.MinimumLevel,
                OverflowMode = source.OverflowMode,
                IncludeParentWriters = source.IncludeParentWriters
            };
            foreach (var writer in source.Writers)
            {
                snapshot.Writers.Add(new LogWriterConfig(writer.Writer, writer.MinimumLevel));
            }

            loggerConfigs[i] = snapshot;
        }

        loggerConfigs[0].OverflowMode = _config.OverflowMode ?? loggerConfigs[0].OverflowMode;
        // All the configurations that match a logger are prefixes of its name, so this order goes from the parents to the children
        Array.Sort(loggerConfigs, static (a, b) => string.CompareOrdinal(a.Name, b.Name));
        return loggerConfigs;
    }

    private ComputedLoggerState CreateLoggerState(Logger logger, LogConfigurationGeneration generation, LoggerConfig[] sortedLoggerConfigs)
    {
        // The most specific configuration wins
        var rootLogger = sortedLoggerConfigs[0];
        var level = rootLogger.MinimumLevel ?? LogLevel.None;
        var overflowMode = rootLogger.OverflowMode;
        var writers = new List<LogWriterConfig>();
        AddWriters(rootLogger);

        foreach (var loggerConfig in sortedLoggerConfigs.AsSpan(1))
        {
            if (!IsLoggerOrChild(logger.Name, loggerConfig.Name))
            {
                continue;
            }

            level = loggerConfig.MinimumLevel ?? level;
            overflowMode = loggerConfig.OverflowMode ?? overflowMode;
            if (!loggerConfig.IncludeParentWriters)
            {
                writers.Clear();
            }

            AddWriters(loggerConfig);
        }

        var state = new ComputedLoggerState(_processor, generation, level, overflowMode ?? LoggerOverflowMode.Default);
        var levelWriters = new HashSet<LogWriter>(ReferenceEqualityComparer.Instance);
        for (var messageLevel = LogLevel.All; messageLevel <= LogLevel.None; messageLevel++)
        {
            levelWriters.Clear();
            if (messageLevel >= level && messageLevel < LogLevel.None)
            {
                foreach (var writerConfig in writers)
                {
                    if (messageLevel >= writerConfig.MinimumLevel && messageLevel >= writerConfig.Writer.MinimumLevel)
                    {
                        levelWriters.Add(writerConfig.Writer);
                    }
                }
            }

            state.WritersPerLevel[(int)messageLevel] = [.. levelWriters];
        }

        return state;

        void AddWriters(LoggerConfig loggerConfig)
        {
            foreach (var writerConfig in loggerConfig.Writers)
            {
                writers.Add(writerConfig);
            }
        }
    }

    /// <summary>
    /// Determines whether a configuration for x.y applies to a logger: it does for x.y and x.y.z, but not for x.yz.
    /// </summary>
    private static bool IsLoggerOrChild(string loggerName, string configName)
        => loggerName.StartsWith(configName, StringComparison.Ordinal) &&
           (loggerName.Length == configName.Length || loggerName[configName.Length] == '.');

    private static void ValidateConfiguration(LogManagerConfig config)
    {
        if (config.AsyncLogMessageQueueCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(config.AsyncLogMessageQueueCapacity),
                config.AsyncLogMessageQueueCapacity,
                "AsyncLogMessageQueueCapacity must be greater than zero.");
        }

        ArgumentOutOfRangeException.ThrowIfGreaterThan(config.AsyncLogMessageQueueCapacity, 1 << 30, nameof(config.AsyncLogMessageQueueCapacity));
        ArgumentOutOfRangeException.ThrowIfLessThan(config.AsyncBatchSize, 1, nameof(config.AsyncBatchSize));
        ArgumentOutOfRangeException.ThrowIfLessThan(config.AsyncFlushInterval, TimeSpan.Zero, nameof(config.AsyncFlushInterval));
        LogDeadline.Validate(config.ShutdownTimeout, nameof(config.ShutdownTimeout));
        ArgumentNullException.ThrowIfNull(config.TimeProvider);
        ValidateLoggerConfigs(config);
    }

    private static void ValidateLoggerConfigs(LogManagerConfig config)
    {
        ValidateLoggerConfig(config.RootLogger, nameof(config.RootLogger));

        foreach (var loggerConfig in config.Loggers)
        {
            ValidateLoggerConfig(loggerConfig, $"Loggers['{loggerConfig.Name}']");
        }
    }

    private static void ValidateLoggerConfig(LoggerConfig loggerConfig, string configPath)
    {
        var writerConfigs = loggerConfig.Writers;
        var index = 0;
        foreach (var writerConfig in writerConfigs)
        {
            if (writerConfig is null)
            {
                throw new ArgumentException(
                    $"{configPath}.Writers[{index}] cannot be null.",
                    nameof(LogManagerConfig));
            }

            if (writerConfig.Writer is null)
            {
                throw new ArgumentException(
                    $"{configPath}.Writers[{index}].Writer cannot be null.",
                    nameof(LogManagerConfig));
            }

            index++;
        }
    }

    private static void ThrowIfNullOrWhiteSpace(string? value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value is null)
        {
            throw new ArgumentNullException(paramName);
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be empty or whitespace.", paramName);
        }
    }
}
