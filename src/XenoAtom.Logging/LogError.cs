// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// Describes a failure inside the logging system.
/// </summary>
/// <param name="Writer">The writer that failed, or <see langword="null"/> if the failure does not come from a writer.</param>
/// <param name="Kind">What failed.</param>
/// <param name="Exception">The exception.</param>
public readonly record struct LogError(LogWriter? Writer, LogErrorKind Kind, Exception Exception);

/// <summary>
/// Defines the operations reported by <see cref="LogError"/>.
/// </summary>
public enum LogErrorKind
{
    /// <summary>
    /// A writer or one of its filters threw for a message. The other writers received the message.
    /// </summary>
    Write,

    /// <summary>
    /// A writer threw while it was flushed.
    /// </summary>
    Flush,

    /// <summary>
    /// A writer threw while it was disposed.
    /// </summary>
    Dispose,

    /// <summary>
    /// Writers could not be closed within the shutdown timeout.
    /// </summary>
    Shutdown,

    /// <summary>
    /// <see cref="LogManagerConfig.TimeProvider"/> threw, or an internal error of the logging system.
    /// </summary>
    Internal,
}
