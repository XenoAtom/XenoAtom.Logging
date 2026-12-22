// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// Caches the messages of the synchronous mode per thread.
/// </summary>
/// <remarks>
/// A rented message leaves the cache, so one that is never returned (a value of an interpolated string threw) is only
/// replaced by a new one. The second slot serves a message logged while another one is being built.
/// </remarks>
internal static class LogMessageInternalThreadCache
{
    [ThreadStatic]
    private static LogMessageInternal? _message0;

    [ThreadStatic]
    private static LogMessageInternal? _message1;

    public static LogMessageInternal Rent()
    {
        var message = _message0;
        if (message is not null)
        {
            _message0 = null;
            return message;
        }

        message = _message1;
        if (message is not null)
        {
            _message1 = null;
            return message;
        }

        return new LogMessageInternal();
    }

    /// <summary>
    /// Resets a message and gives it back. The caller must not use it anymore.
    /// </summary>
    public static void Return(LogMessageInternal message)
    {
        message.Reset();
        message.TrimRetainedTextBuffer();

        if (_message0 is null)
        {
            _message0 = message;
        }
        else if (_message1 is null)
        {
            _message1 = message;
        }
        else
        {
            message.TrimRetainedTextBuffer(0);
        }
    }
}
