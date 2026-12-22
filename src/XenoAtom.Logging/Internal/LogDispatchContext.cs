// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// The state of the current thread while it runs writers.
/// </summary>
internal static class LogDispatchContext
{
    /// <summary>
    /// The nesting depth from which messages are dropped: a writer can log, but a writer that logs for each message it
    /// receives must not feed itself forever.
    /// </summary>
    public const int MaxNestingDepth = 2;

    /// <summary>
    /// Zero outside of writers, otherwise the nesting depth of the message being written plus one.
    /// </summary>
    [ThreadStatic]
    public static int Depth;

    /// <summary>
    /// Indicates that the current thread runs the error handler of the user.
    /// </summary>
    [ThreadStatic]
    public static bool IsInErrorHandler;
}
