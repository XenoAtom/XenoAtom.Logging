// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Collections;
using System.ComponentModel;

namespace XenoAtom.Logging;

/// <summary>
/// Represents the root configuration used to initialize <see cref="LogManager"/>.
/// </summary>
public sealed class LogManagerConfig
{
    internal readonly Dictionary<string, LoggerConfig> LoggerConfigs = new();

    internal Action? ApplyChangesCallback;

    private Action<Exception>? _asyncErrorHandler;

    /// <summary>
    /// Initializes a new instance of <see cref="LogManagerConfig"/>.
    /// </summary>
    public LogManagerConfig()
    {
        RootLogger = new LoggerConfig("");
        Loggers = new LoggerConfigCollection(this);
    }

    /// <summary>
    /// Gets or sets the time provider used to timestamp log entries.
    /// </summary>
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;

    /// <summary>
    /// Gets or sets a value indicating whether <see cref="LogMessage.MonotonicTime"/> is set. It reads a second clock for each
    /// message, so it is disabled by default.
    /// </summary>
    public bool IncludeMonotonicTime { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the values of interpolated messages are also added as properties.
    /// </summary>
    /// <remarks>
    /// The name of a property is the expression in the source code: <c>logger.Info($"User {userId} connected")</c> adds the
    /// property <c>userId</c>. Use <see cref="LogMethodAttribute"/> or <see cref="LogMessageBuilder.AppendProperty(string, string?, int)"/>
    /// to choose the names. It is disabled by default, because it copies each value.
    /// </remarks>
    public bool CaptureInterpolatedValues { get; set; }

    /// <summary>
    /// Gets or sets the target queue capacity for asynchronous processing.
    /// </summary>
    /// <remarks>
    /// The overflow mode of the logger applies when the queue is full. The value must be greater than zero.
    /// </remarks>
    public int AsyncLogMessageQueueCapacity { get; set; } = 8192;

    /// <summary>
    /// Gets or sets the number of messages after which writers are flushed in asynchronous mode, even if the queue is never empty.
    /// </summary>
    public int AsyncBatchSize { get; set; } = 1024;

    /// <summary>
    /// Gets or sets the time after which a written message is flushed in asynchronous mode, even if the queue is never empty.
    /// </summary>
    public TimeSpan AsyncFlushInterval { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Gets or sets a value indicating whether writers are flushed as soon as the asynchronous queue is empty.
    /// </summary>
    /// <remarks>
    /// Set it to <see langword="false"/> when a flush is expensive, to group more messages: a message is then flushed after
    /// <see cref="AsyncBatchSize"/> messages or <see cref="AsyncFlushInterval"/>.
    /// </remarks>
    public bool AsyncFlushOnIdle { get; set; } = true;

    /// <summary>
    /// Gets or sets the level from which writers are flushed right after a message, in both modes.
    /// </summary>
    /// <remarks>The default is <see cref="LogLevel.Fatal"/>. Use <see cref="LogLevel.None"/> to disable it.</remarks>
    public LogLevel FlushLevel { get; set; } = LogLevel.Fatal;

    /// <summary>
    /// Gets or sets the time to wait for writers when logging is shut down or flushed without an explicit timeout, and when
    /// a writer is removed. Use <see cref="Timeout.InfiniteTimeSpan"/> to wait without limit.
    /// </summary>
    public TimeSpan ShutdownTimeout { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Gets or sets a value indicating whether writers are flushed when the process exits or fails with an unhandled exception.
    /// </summary>
    public bool FlushOnProcessExit { get; set; } = true;

    /// <summary>
    /// Gets or sets an optional callback invoked for each error of a writer, in both modes.
    /// </summary>
    /// <remarks>
    /// The callback is invoked on the thread that runs the writer, possibly on several threads at once in synchronous mode. It
    /// should return quickly. An exception it throws is ignored, and it is not called for an error that it causes itself.
    /// </remarks>
    public Action<LogError>? ErrorHandler { get; set; }

    /// <summary>
    /// Gets or sets an optional callback invoked with the exception of each error of a writer.
    /// </summary>
    [Obsolete("Use ErrorHandler instead: it is called in both modes and tells which writer failed.")]
    public Action<Exception>? AsyncErrorHandler
    {
        get => _asyncErrorHandler;
        set
        {
            _asyncErrorHandler = value;
            ErrorHandler = value is null ? null : error => value(error.Exception);
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether an exception of a writer is thrown to the code that logs, in synchronous mode.
    /// </summary>
    /// <remarks>
    /// This is meant for tests. The exception is thrown once all writers received the message. The default is
    /// <see langword="false"/>: a failure of the logging system does not affect the application.
    /// </remarks>
    public bool ThrowOnWriterError { get; set; }

    /// <summary>
    /// Gets the root logger configuration applied to all categories.
    /// </summary>
    public LoggerConfig RootLogger { get; }

    /// <summary>
    /// Gets or sets the default overflow mode for asynchronous processing.
    /// </summary>
    public LoggerOverflowMode? OverflowMode { get; set; }
    
    /// <summary>
    /// Gets the collection of per-category logger configurations.
    /// </summary>
    public LoggerConfigCollection Loggers { get; }

    /// <summary>
    /// Gets or creates a logger configuration for <paramref name="loggerName"/>.
    /// </summary>
    /// <param name="loggerName">The logger category name.</param>
    /// <returns>The existing or created <see cref="LoggerConfig"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="loggerName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="loggerName"/> is empty or whitespace.</exception>
    public LoggerConfig GetLoggerConfig(string loggerName)
    {
        ThrowIfNullOrWhiteSpace(loggerName);
        if (!LoggerConfigs.TryGetValue(loggerName, out var logger))
        {
            logger = new LoggerConfig(loggerName);
            LoggerConfigs[loggerName] = logger;
        }
        return logger;
    }

    /// <summary>
    /// Removes a logger configuration.
    /// </summary>
    /// <param name="loggerName">The logger category name.</param>
    /// <exception cref="ArgumentNullException"><paramref name="loggerName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="loggerName"/> is empty or whitespace.</exception>
    public void RemoveLoggerConfig(string loggerName)
    {
        ThrowIfNullOrWhiteSpace(loggerName);
        LoggerConfigs.Remove(loggerName);
    }
    
    /// <summary>
    /// Sets the minimum level for a logger configuration.
    /// </summary>
    /// <param name="loggerName">The logger category name.</param>
    /// <param name="level">The minimum level to assign.</param>
    /// <exception cref="ArgumentNullException"><paramref name="loggerName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="loggerName"/> is empty or whitespace.</exception>
    public void SetLogLevel(string loggerName, LogLevel level)
    {
        ThrowIfNullOrWhiteSpace(loggerName);
        var loggerConfig = GetLoggerConfig(loggerName);
        loggerConfig.MinimumLevel = level;
    }

    /// <summary>
    /// Applies pending configuration changes to already-created loggers.
    /// </summary>
    /// <remarks>
    /// Writers that are not in the configuration anymore receive the messages logged before this call, then they are flushed
    /// and disposed. This method waits for it, for at most <see cref="ShutdownTimeout"/>. The settings of this class other
    /// than levels, overflow modes, writers and <see cref="ErrorHandler"/> are only read by the initialization.
    /// </remarks>
    /// <exception cref="ArgumentException">A writer configuration is invalid.</exception>
    public void ApplyChanges()
    {
        ApplyChangesCallback?.Invoke();
    }

    private static void ThrowIfNullOrWhiteSpace(string? value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null)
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

/// <summary>
/// A collection of <see cref="LoggerConfig"/>.
/// </summary>
public sealed class LoggerConfigCollection : IEnumerable<LoggerConfig>
{
    private readonly LogManagerConfig _config;

    internal LoggerConfigCollection(LogManagerConfig config)
    {
        _config = config;
    }

    /// <summary>
    /// Adds or updates a logger configuration with a minimum level.
    /// </summary>
    /// <param name="name">The logger category name.</param>
    /// <param name="level">The minimum level for the category.</param>
    public void Add(string name, LogLevel level)
    {
        _config.SetLogLevel(name, level);
    }

    /// <summary>
    /// Adds or updates a logger configuration with a minimum level and writers.
    /// </summary>
    /// <param name="name">The logger category name.</param>
    /// <param name="level">The minimum level for the category.</param>
    /// <param name="writerConfigs">The writer configurations to attach.</param>
    /// <param name="includeParents">Whether parent logger writers are inherited.</param>
    public void Add(string name, LogLevel level, ReadOnlySpan<LogWriterConfig> writerConfigs, bool includeParents = true)
    {
        var loggerConfig = _config.GetLoggerConfig(name);
        loggerConfig.MinimumLevel = level;
        loggerConfig.IncludeParentWriters = includeParents;
        foreach (var writerConfig in writerConfigs)
        {
            loggerConfig.Writers.Add(writerConfig);
        }
    }

    /// <summary>
    /// Adds or updates a logger configuration with writers.
    /// </summary>
    /// <param name="name">The logger category name.</param>
    /// <param name="writerConfigs">The writer configurations to attach.</param>
    /// <param name="includeParents">Whether parent logger writers are inherited.</param>
    public void Add(string name, ReadOnlySpan<LogWriterConfig> writerConfigs, bool includeParents = true)
    {
        var loggerConfig = _config.GetLoggerConfig(name);
        loggerConfig.IncludeParentWriters = includeParents;
        foreach (var writerConfig in writerConfigs)
        {
            loggerConfig.Writers.Add(writerConfig);
        }
    }

    /// <summary>
    /// Gets an enumerator over configured loggers.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Dictionary<string, LoggerConfig>.ValueCollection.Enumerator GetEnumerator() => _config.LoggerConfigs.Values.GetEnumerator();

    IEnumerator<LoggerConfig> IEnumerable<LoggerConfig>.GetEnumerator() => GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
