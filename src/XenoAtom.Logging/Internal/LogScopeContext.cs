// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging;

/// <summary>
/// The active scopes of the current asynchronous flow.
/// </summary>
internal static class LogScopeContext
{
    private static readonly AsyncLocal<LogScopeNode?> CurrentNode = new();

    public static LogScopeNode? Current => CurrentNode.Value;

    public static LogScopeNode Push(LogPropertiesReader properties)
    {
        var node = new LogScopeNode(CurrentNode.Value, properties);
        CurrentNode.Value = node;
        return node;
    }

    public static void Pop(LogScopeNode node)
    {
        node.IsEnded = true;

        // Scopes can end in another order than the reverse of their start. A scope that ends before an inner one stays visible
        // until the inner one ends.
        var current = CurrentNode.Value;
        var active = current;
        while (active is { IsEnded: true })
        {
            active = active.Parent;
        }

        if (!ReferenceEquals(active, current))
        {
            CurrentNode.Value = active;
        }
    }
}

/// <summary>
/// A scope and the ones around it.
/// </summary>
/// <remarks>
/// Its properties never change: messages in a queue and other asynchronous flows can read them after the end of the scope.
/// </remarks>
internal sealed class LogScopeNode
{
    private readonly byte[] _payload;
    private readonly int _count;
    private volatile bool _isEnded;

    public LogScopeNode(LogScopeNode? parent, LogPropertiesReader properties)
    {
        Parent = parent;
        Depth = parent is null ? 1 : parent.Depth + 1;
        _payload = properties.Payload.ToArray();
        _count = properties.Count;
    }

    /// <summary>
    /// Creates the scopes of a record.
    /// </summary>
    /// <returns>The innermost scope, or <see langword="null"/> without any scope.</returns>
    public static LogScopeNode? Create(LogRecordScopes scopes)
    {
        LogScopeNode? node = null;
        var properties = new LogProperties();
        foreach (var scope in scopes)
        {
            properties.Reset();
            properties.AddRange(scope);
            node = new LogScopeNode(node, properties.AsReader());
        }

        properties.Dispose();
        return node;
    }

    public LogScopeNode? Parent { get; }

    /// <summary>
    /// Gets the number of scopes from the outermost one to this one.
    /// </summary>
    public int Depth { get; }

    public LogPropertiesReader Properties => new(_payload, _count);

    public bool IsEnded
    {
        get => _isEnded;
        set => _isEnded = value;
    }
}
