// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

/// <summary>
/// The kind of value that the text of a <see cref="LogProperty"/> represents.
/// </summary>
/// <remarks>
/// The text is always formatted with the invariant culture. Use <see cref="LogProperty.TryGetValue{T}"/> to read the value.
/// </remarks>
public enum LogPropertyKind : byte
{
    /// <summary>Any text.</summary>
    Text = 0,

    /// <summary>No value. The text is <c>null</c>.</summary>
    Null = 1,

    /// <summary><c>True</c> or <c>False</c>.</summary>
    Boolean = 2,

    /// <summary>An integer of any size, in decimal.</summary>
    Integer = 3,

    /// <summary>A <see cref="float"/>, <see cref="double"/> or <see cref="Half"/>, in the shortest text that gives the same value.</summary>
    FloatingPoint = 4,

    /// <summary>A <see cref="decimal"/>.</summary>
    Decimal = 5,

    /// <summary>A <see cref="System.DateTime"/> or <see cref="DateTimeOffset"/>, in the ISO 8601 round-trip format.</summary>
    DateTime = 6,

    /// <summary>A <see cref="DateOnly"/>, in the ISO 8601 format.</summary>
    Date = 7,

    /// <summary>A <see cref="TimeOnly"/>, in the ISO 8601 format.</summary>
    Time = 8,

    /// <summary>A <see cref="TimeSpan"/>, in its constant format, such as <c>1.02:03:04.5000000</c>.</summary>
    Duration = 9,

    /// <summary>A <see cref="System.Guid"/>.</summary>
    Guid = 10
}

internal static class LogPropertyKinds
{
    /// <summary>
    /// Gets the kind of a type. The JIT reduces it to a constant for value types.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static LogPropertyKind Of<T>(T value)
    {
        // A value passed through ISpanFormattable still has its original kind. Value-type calls fold this to typeof(T).
        var type = typeof(T).IsValueType || value is null ? typeof(T) : value.GetType();
        if (type == typeof(int) || type == typeof(long) || type == typeof(uint) || type == typeof(ulong) ||
            type == typeof(short) || type == typeof(ushort) || type == typeof(byte) || type == typeof(sbyte) ||
            type == typeof(nint) || type == typeof(nuint) || type == typeof(Int128) || type == typeof(UInt128))
        {
            return LogPropertyKind.Integer;
        }

        if (type == typeof(double) || type == typeof(float) || type == typeof(Half)) return LogPropertyKind.FloatingPoint;
        if (type == typeof(decimal)) return LogPropertyKind.Decimal;
        if (type == typeof(DateTime) || type == typeof(DateTimeOffset)) return LogPropertyKind.DateTime;
        if (type == typeof(DateOnly)) return LogPropertyKind.Date;
        if (type == typeof(TimeOnly)) return LogPropertyKind.Time;
        if (type == typeof(TimeSpan)) return LogPropertyKind.Duration;
        if (type == typeof(Guid)) return LogPropertyKind.Guid;
        return LogPropertyKind.Text;
    }

    /// <summary>
    /// Gets the format of the text of a property, or <see langword="null"/> for the default format of the type.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string? GetFormat(LogPropertyKind kind)
        => kind is LogPropertyKind.DateTime or LogPropertyKind.Date or LogPropertyKind.Time ? "O" : null;
}
