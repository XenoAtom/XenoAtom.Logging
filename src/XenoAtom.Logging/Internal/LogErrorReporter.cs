// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// Counts the errors of writers and forwards them to the handler of the user.
/// </summary>
internal sealed class LogErrorReporter(Func<Action<LogError>?> getHandler)
{
    private long _count;

    public long Count => Interlocked.Read(ref _count);

    /// <summary>
    /// Counts an error that another reporter already counted for its writer, and forwards it.
    /// </summary>
    public void Forward(LogError error)
    {
        Interlocked.Increment(ref _count);
        getHandler()?.Invoke(error);
    }

    public void Report(LogWriter? writer, LogErrorKind kind, Exception exception)
    {
        Interlocked.Increment(ref _count);
        writer?.IncrementErrorCount();

        // A handler that logs to the failing writer must not call itself
        var thread = LogThreadState.Current;
        if (thread.IsInErrorHandler)
        {
            return;
        }

        thread.IsInErrorHandler = true;
        try
        {
            getHandler()?.Invoke(new LogError(writer, kind, exception));
        }
        catch
        {
            // A failing handler must not stop logging.
        }
        finally
        {
            thread.IsInErrorHandler = false;
        }
    }
}
