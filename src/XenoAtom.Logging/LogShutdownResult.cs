// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// The result of <see cref="LogManager.Shutdown(TimeSpan)"/>.
/// </summary>
/// <param name="WritersClosed">
/// Indicates whether all writers were flushed and disposed. Otherwise a writer was still busy at the end of the timeout:
/// they are closed later, if that writer returns.
/// </param>
/// <param name="LostMessages">The number of queued messages that were not written before the timeout.</param>
public readonly record struct LogShutdownResult(bool WritersClosed, long LostMessages)
{
    /// <summary>
    /// Gets a value indicating whether every message was written and all writers are closed.
    /// </summary>
    public bool IsComplete => WritersClosed && LostMessages == 0;
}
