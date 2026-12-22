// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

/// <summary>
/// The logging state of a thread. A log call reads it once, then only accesses memory of its own thread.
/// </summary>
internal sealed class LogThreadState
{
    /// <summary>
    /// The nesting depth from which messages are dropped: a writer can log, but a writer that logs for each message it
    /// receives must not feed itself forever.
    /// </summary>
    public const int MaxNestingDepth = 2;

    // The states of all threads. A thread keeps its own state alive, so the state of an ended thread disappears.
    private static readonly List<WeakReference<LogThreadState>> States = [];
    private static int _pruneCount = 64;

    [ThreadStatic]
    private static LogThreadState? _current;

    // Written by this thread only, and read by the threads that close a generation
    private int _generationId;

    private LogMessageInternal? _message0;
    private LogMessageInternal? _message1;

    /// <summary>
    /// Zero outside of writers, otherwise the nesting depth of the message being written plus one.
    /// </summary>
    public int Depth;

    /// <summary>
    /// Indicates that the thread runs the error handler of the user.
    /// </summary>
    public bool IsInErrorHandler;

    public Thread Thread { get; } = Thread.CurrentThread;

    /// <summary>
    /// Gets the state of the current thread.
    /// </summary>
    public static LogThreadState Current => _current ?? Create();

    /// <summary>
    /// Gets or sets the identifier of the generation that this thread uses, or zero.
    /// </summary>
    public int GenerationId
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Volatile.Read(ref _generationId);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Volatile.Write(ref _generationId, value);
    }

    /// <summary>
    /// Determines whether a thread uses a generation.
    /// </summary>
    public static bool IsGenerationInUse(int generationId)
    {
        lock (States)
        {
            foreach (var reference in States)
            {
                if (reference.TryGetTarget(out var state) && state.GenerationId == generationId)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Gets a message for a log call of this thread.
    /// </summary>
    public LogMessageInternal RentMessage()
    {
        if (_message0 is { } message)
        {
            _message0 = null;
            return message;
        }

        message = _message1;
        _message1 = null;
        return message ?? new LogMessageInternal();
    }

    /// <summary>
    /// Resets a message and gives it back. The caller must not use it anymore.
    /// </summary>
    public void ReturnMessage(LogMessageInternal message)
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

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static LogThreadState Create()
    {
        var state = new LogThreadState();
        lock (States)
        {
            if (States.Count >= _pruneCount)
            {
                States.RemoveAll(static reference => !reference.TryGetTarget(out _));
                _pruneCount = Math.Max(64, States.Count * 2);
            }

            States.Add(new WeakReference<LogThreadState>(state));
        }

        return _current = state;
    }
}
