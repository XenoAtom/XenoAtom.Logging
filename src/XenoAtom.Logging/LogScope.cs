// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// The scopes that were active when a message was logged, from the outermost to the innermost.
/// </summary>
public readonly ref struct LogScope
{
    private readonly LogScopeNode? _node;

    internal LogScope(LogScopeNode? node)
    {
        _node = node;
    }

    /// <summary>
    /// Gets an empty scope.
    /// </summary>
    public static LogScope Empty => default;

    internal LogScopeNode? Innermost => _node;

    /// <summary>
    /// Gets the number of active nested scopes.
    /// </summary>
    public int Count => _node?.Depth ?? 0;

    /// <summary>
    /// Gets the properties for a nested scope by index.
    /// </summary>
    /// <param name="index">The index of the scope. Zero is the outermost scope.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is not the index of a scope.</exception>
    public LogPropertiesReader this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
            var node = _node!;
            while (node.Depth > index + 1)
            {
                node = node.Parent!;
            }

            return node.Properties;
        }
    }
}
