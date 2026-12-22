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
        var current = CurrentNode.Value;
        if (current is null)
        {
            return;
        }

        if (ReferenceEquals(current.Identity, node))
        {
            var active = current.Parent;
            while (active is { IsEnded: true })
            {
                active = active.Parent;
            }

            CurrentNode.Value = active;
            return;
        }

        // Only this flow ends a scope. Never mutate nodes inherited by another ExecutionContext or captured by a message.
        var target = current.Parent;
        while (target is not null && !ReferenceEquals(target.Identity, node))
        {
            target = target.Parent;
        }

        if (target is null || target.IsEnded)
        {
            return;
        }

        // Out-of-order disposal is uncommon. Copy just the path to the ended scope and share the immutable property payloads.
        var path = new List<LogScopeNode>();
        for (var scan = current; !ReferenceEquals(scan, target); scan = scan.Parent!)
        {
            path.Add(scan);
        }

        var replacement = new LogScopeNode(target, target.Parent, isEnded: true);
        for (var i = path.Count - 1; i >= 0; i--)
        {
            replacement = new LogScopeNode(path[i], replacement, path[i].IsEnded);
        }

        CurrentNode.Value = replacement;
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

    public LogScopeNode(LogScopeNode? parent, LogPropertiesReader properties)
    {
        Parent = parent;
        Depth = parent is null ? 1 : parent.Depth + 1;
        _payload = properties.Payload.ToArray();
        _count = properties.Count;
        Identity = this;
    }

    internal LogScopeNode(LogScopeNode source, LogScopeNode? parent, bool isEnded)
    {
        Parent = parent;
        Depth = source.Depth;
        _payload = source._payload;
        _count = source._count;
        Identity = source.Identity;
        IsEnded = isEnded;
    }

    /// <summary>
    /// Creates the scopes of a record.
    /// </summary>
    /// <returns>The innermost scope, or <see langword="null"/> without any scope.</returns>
    public static LogScopeNode? Create(LogRecordScopes scopes)
    {
        LogScopeNode? node = null;
        using var properties = new LogProperties();
        foreach (var scope in scopes)
        {
            properties.Reset();
            properties.AddRange(scope);
            node = new LogScopeNode(node, properties.AsReader());
        }

        return node;
    }

    public LogScopeNode? Parent { get; }

    public LogScopeNode Identity { get; }

    /// <summary>
    /// Gets the number of scopes from the outermost one to this one.
    /// </summary>
    public int Depth { get; }

    public LogPropertiesReader Properties => new(_payload, _count);

    public bool IsEnded { get; }
}
