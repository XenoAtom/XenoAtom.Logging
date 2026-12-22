// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// Defines the behavior when the asynchronous queue reaches capacity.
/// </summary>
/// <remarks>
/// The last eighth of the queue is reserved for messages at <see cref="LogLevel.Warn"/> and above, so that a flood of less
/// important messages cannot push them out. A message logged by a writer is dropped instead of blocking.
/// </remarks>
public enum LoggerOverflowMode
{
    /// <summary>
    /// Drops the message. Once there is room again, a warning with the number of dropped messages is written.
    /// </summary>
    DropAndNotify,

    /// <summary>
    /// Drops the message. The drop is only visible in <see cref="LogManager.GetDiagnostics"/>.
    /// </summary>
    Drop,

    /// <summary>
    /// Blocks the producer thread until capacity is available.
    /// </summary>
    Block,

    /// <summary>
    /// Same as <see cref="Block"/>. The queue never grew beyond its capacity.
    /// </summary>
    [Obsolete("Use Block instead: this mode has always blocked.")]
    Allocate,

    /// <summary>
    /// Uses the default overflow mode.
    /// </summary>
    Default = DropAndNotify
}
