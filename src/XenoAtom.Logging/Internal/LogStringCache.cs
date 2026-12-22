// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Text;

namespace XenoAtom.Logging;

/// <summary>
/// Reuses the strings that are often the same in records, such as the names of events and of threads.
/// </summary>
/// <remarks>
/// The size is fixed, whatever the records contain: a string replaces the one that was at the same place. A race between threads
/// only costs an allocation.
/// </remarks>
internal static class LogStringCache
{
    private const int MaxLength = 256;
    private static readonly string?[] Entries = new string?[512];

    public static string? GetString(ReadOnlySpan<byte> utf8Text)
    {
        if (utf8Text.IsEmpty)
        {
            return null;
        }

        if (utf8Text.Length > MaxLength)
        {
            return Encoding.UTF8.GetString(utf8Text);
        }

        Span<char> buffer = stackalloc char[MaxLength];
        var text = buffer[..Encoding.UTF8.GetChars(utf8Text, buffer)];
        ref var entry = ref Entries[(uint)string.GetHashCode(text) % (uint)Entries.Length];
        var cached = Volatile.Read(ref entry);
        if (cached is not null && text.SequenceEqual(cached))
        {
            return cached;
        }

        var value = text.ToString();
        Volatile.Write(ref entry, value);
        return value;
    }
}
