// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// Runs writers so that a failing one affects neither the other writers nor the caller.
/// </summary>
internal static class LogMessageDispatcher
{
    /// <summary>
    /// Gives a message to all writers.
    /// </summary>
    /// <returns>The first exception thrown by a writer, already reported, or <see langword="null"/>.</returns>
    public static Exception? Dispatch(LogThreadState thread, LogMessageInternal message, LogWriter[] writers, LogErrorReporter errors)
    {
        Exception? firstException = null;
        var previousDepth = thread.Depth;
        var wasInErrorHandler = thread.IsInErrorHandler;
        thread.Depth = message.NestingDepth + 1;
        thread.IsInErrorHandler |= message.IsFromErrorHandler;
        try
        {
            var logMessage = new LogMessage(message);
            foreach (var writer in writers)
            {
                try
                {
                    writer.LogInternal(logMessage);
                }
                catch (Exception exception)
                {
                    firstException ??= exception;
                    errors.Report(writer, LogErrorKind.Write, exception);
                }
            }
        }
        finally
        {
            thread.Depth = previousDepth;
            thread.IsInErrorHandler = wasInErrorHandler;
        }

        return firstException;
    }

    /// <summary>
    /// Ends a batch for the writers that received a message since their last batch.
    /// </summary>
    public static void CompleteBatch(LogWriter[] writers, LogErrorReporter errors)
    {
        foreach (var writer in writers)
        {
            if (!writer.TakeNeedsFlush())
            {
                continue;
            }

            RunWriterAction(writer, LogErrorKind.Flush, errors, static (writer, _) =>
            {
                writer.OnBatchCompleted();
                return true;
            }, 0);
        }
    }

    /// <summary>
    /// Flushes all writers.
    /// </summary>
    /// <returns><see langword="true"/> if every writer flushed in time and without error.</returns>
    public static bool Flush(LogWriter[] writers, LogErrorReporter errors, long deadline)
    {
        var success = true;
        foreach (var writer in writers)
        {
            success &= RunWriterAction(writer, LogErrorKind.Flush, errors, static (writer, deadline) =>
            {
                writer.TakeNeedsFlush();
                return writer.Flush(LogDeadline.GetRemaining(deadline));
            }, deadline);
        }

        return success;
    }

    /// <summary>
    /// Flushes and disposes writers. The caller guarantees that no log call uses them anymore.
    /// </summary>
    /// <returns><see langword="true"/> if every writer flushed and disposed successfully.</returns>
    public static bool FlushAndDispose(LogWriter[] writers, LogErrorReporter errors, long deadline)
    {
        var success = Flush(writers, errors, deadline);
        foreach (var writer in writers)
        {
            success &= RunWriterAction(writer, LogErrorKind.Dispose, errors, static (writer, _) =>
            {
                writer.Dispose();
                return true;
            }, 0);
        }

        return success;
    }

    private static bool RunWriterAction(LogWriter writer, LogErrorKind kind, LogErrorReporter errors, Func<LogWriter, long, bool> action, long state)
    {
        var thread = LogThreadState.Current;
        var previousDepth = thread.Depth;
        thread.Depth = previousDepth + 1;
        try
        {
            return action(writer, state);
        }
        catch (Exception exception)
        {
            errors.Report(writer, kind, exception);
            return false;
        }
        finally
        {
            thread.Depth = previousDepth;
        }
    }
}

/// <summary>
/// Helpers for a point in time after which to stop waiting, in the unit of <see cref="Environment.TickCount64"/>.
/// </summary>
internal static class LogDeadline
{
    public static long FromTimeout(TimeSpan timeout)
        => timeout == Timeout.InfiniteTimeSpan ? long.MaxValue : Environment.TickCount64 + (long)timeout.TotalMilliseconds;

    public static TimeSpan GetRemaining(long deadline)
        => deadline == long.MaxValue ? Timeout.InfiniteTimeSpan : TimeSpan.FromMilliseconds(Math.Max(0, deadline - Environment.TickCount64));

    /// <summary>
    /// Validates a timeout given by the user.
    /// </summary>
    public static void Validate(TimeSpan timeout, string parameterName)
    {
        if (timeout != Timeout.InfiniteTimeSpan && (timeout < TimeSpan.Zero || timeout.TotalMilliseconds > int.MaxValue))
        {
            throw new ArgumentOutOfRangeException(parameterName, timeout, "The timeout must be positive or Timeout.InfiniteTimeSpan, and at most int.MaxValue milliseconds.");
        }
    }
}
