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
    public static LogPropertyKind Of<T>()
    {
        if (typeof(T) == typeof(int) || typeof(T) == typeof(long) || typeof(T) == typeof(uint) || typeof(T) == typeof(ulong) ||
            typeof(T) == typeof(short) || typeof(T) == typeof(ushort) || typeof(T) == typeof(byte) || typeof(T) == typeof(sbyte) ||
            typeof(T) == typeof(nint) || typeof(T) == typeof(nuint) || typeof(T) == typeof(Int128) || typeof(T) == typeof(UInt128))
        {
            return LogPropertyKind.Integer;
        }

        if (typeof(T) == typeof(double) || typeof(T) == typeof(float) || typeof(T) == typeof(Half)) return LogPropertyKind.FloatingPoint;
        if (typeof(T) == typeof(decimal)) return LogPropertyKind.Decimal;
        if (typeof(T) == typeof(DateTime) || typeof(T) == typeof(DateTimeOffset)) return LogPropertyKind.DateTime;
        if (typeof(T) == typeof(DateOnly)) return LogPropertyKind.Date;
        if (typeof(T) == typeof(TimeOnly)) return LogPropertyKind.Time;
        if (typeof(T) == typeof(TimeSpan)) return LogPropertyKind.Duration;
        if (typeof(T) == typeof(Guid)) return LogPropertyKind.Guid;
        return LogPropertyKind.Text;
    }

    /// <summary>
    /// Gets the format of the text of a property, or <see langword="null"/> for the default format of the type.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string? GetFormat(LogPropertyKind kind)
        => kind is LogPropertyKind.DateTime or LogPropertyKind.Date or LogPropertyKind.Time ? "O" : null;
}
