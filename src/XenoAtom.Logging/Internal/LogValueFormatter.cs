// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace XenoAtom.Logging;

/// <summary>
/// Formats a value with the invariant culture, without boxing it.
/// </summary>
internal static class LogValueFormatter
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryFormat<T>([DisallowNull] T value, Span<char> destination, out int charsWritten, string? format) where T : ISpanFormattable?
        => typeof(T).IsEnum
            ? TryFormatEnum(value, destination, out charsWritten, format)
            : value.TryFormat(destination, out charsWritten, format, CultureInfo.InvariantCulture);

    private static bool TryFormatEnum<T>(T value, Span<char> destination, out int charsWritten, string? format)
    {
        // Enum implements ISpanFormattable with a call that boxes the value. Enum.TryFormat does not, but has a constraint that T
        // cannot satisfy here: this handler of the runtime calls it.
        var handler = new DefaultInterpolatedStringHandler(0, 1, CultureInfo.InvariantCulture, destination);
        handler.AppendFormatted(value, format);
        var text = handler.Text;
        var isFormatted = text.TryCopyTo(destination);
        charsWritten = isFormatted ? text.Length : 0;
        handler.Clear();
        return isFormatted;
    }
}
