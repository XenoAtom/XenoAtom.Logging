// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// The result of <see cref="LogManager.Shutdown(TimeSpan)"/>.
/// </summary>
/// <param name="WritersClosed">
/// Indicates whether all writers were successfully flushed and disposed. Otherwise cleanup failed, or a writer was still
/// busy at the end of the timeout. Pending cleanup continues if that writer returns; failed cleanup is not retried.
/// </param>
/// <param name="LostMessages">The number of queued messages that were not written before the timeout.</param>
public readonly record struct LogShutdownResult(bool WritersClosed, long LostMessages)
{
    /// <summary>
    /// Gets a value indicating whether no queued messages were lost at shutdown and all writers were successfully closed.
    /// </summary>
    public bool IsComplete => WritersClosed && LostMessages == 0;
}
