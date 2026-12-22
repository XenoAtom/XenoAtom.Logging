// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging.Writers;

/// <summary>
/// The options of an <see cref="AsyncLogWriter"/>.
/// </summary>
/// <remarks>The defaults are those of the asynchronous mode in <see cref="LogManagerConfig"/>.</remarks>
public sealed class AsyncLogWriterOptions
{
    /// <summary>
    /// Gets or sets the capacity of the queue.
    /// </summary>
    public int QueueCapacity { get; set; } = 8192;

    /// <summary>
    /// Gets or sets what happens to a message when the queue is full.
    /// </summary>
    /// <remarks>
    /// With <see cref="LoggerOverflowMode.Block"/>, the thread that runs writers waits: the code that logs in synchronous mode, or
    /// the thread shared by all writers in asynchronous mode.
    /// </remarks>
    public LoggerOverflowMode OverflowMode { get; set; } = LoggerOverflowMode.DropAndNotify;

    /// <summary>
    /// Gets or sets the number of messages after which a batch ends, even if the queue is never empty.
    /// </summary>
    public int BatchSize { get; set; } = 1024;

    /// <summary>
    /// Gets or sets the time after which a batch ends, even if the queue is never empty.
    /// </summary>
    public TimeSpan FlushInterval { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Gets or sets a value indicating whether a batch ends as soon as the queue is empty.
    /// </summary>
    /// <remarks>
    /// Set it to <see langword="false"/> when ending a batch is expensive, such as a transaction of a database.
    /// </remarks>
    public bool FlushOnIdle { get; set; } = true;

    /// <summary>
    /// Gets or sets the level from which a batch ends right after a message.
    /// </summary>
    public LogLevel FlushLevel { get; set; } = LogLevel.Fatal;

    /// <summary>
    /// Gets or sets the time to wait for the messages in the queue when the writer is disposed or flushed without a timeout.
    /// </summary>
    public TimeSpan ShutdownTimeout { get; set; } = TimeSpan.FromSeconds(5);
}
