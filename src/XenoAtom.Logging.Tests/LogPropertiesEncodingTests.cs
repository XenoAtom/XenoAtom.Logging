// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace XenoAtom.Logging.Tests;

[TestClass]
public class LogPropertiesEncodingTests
{
    [TestMethod]
    public void LogProperties_EnumeratesMixedEntriesInOrder()
    {
        using var properties = new LogProperties
        {
            ("Int", 42),
            ("Flag", true),
            ("Name", "Ada")
        };
        properties.Add("Span", "value".AsSpan());
        properties.Add("unnamed-value");

        var list = Read(properties);
        Assert.AreEqual(5, list.Count);
        Assert.AreEqual(("Int", "42"), list[0]);
        Assert.AreEqual(("Flag", "True"), list[1]);
        Assert.AreEqual(("Name", "Ada"), list[2]);
        Assert.AreEqual(("Span", "value"), list[3]);
        Assert.AreEqual((string.Empty, "unnamed-value"), list[4]);
    }

    [TestMethod]
    public void LogProperties_KeepKindsAndReadBack()
    {
        var date = new DateTimeOffset(2026, 12, 22, 10, 20, 30, 456, TimeSpan.FromHours(2)).AddTicks(7);
        var guid = Guid.NewGuid();
        using var properties = new LogProperties
        {
            ("int", int.MinValue), ("huge", UInt128.MaxValue), ("double", 0.1), ("decimal", 1.10m), ("flag", false), ("date", date),
            ("day", new DateOnly(2026, 12, 22)), ("time", new TimeOnly(1, 2, 3)), ("duration", TimeSpan.FromDays(1.5)), ("guid", guid),
            ("text", "12"), ("null", (int?)null), ("char", 'c'),
        };

        AssertValue(properties, "int", LogPropertyKind.Integer, int.MinValue);
        AssertValue(properties, "huge", LogPropertyKind.Integer, UInt128.MaxValue);
        AssertValue(properties, "double", LogPropertyKind.FloatingPoint, 0.1);
        AssertValue(properties, "decimal", LogPropertyKind.Decimal, 1.10m);
        AssertValue(properties, "flag", LogPropertyKind.Boolean, false);
        AssertValue(properties, "date", LogPropertyKind.DateTime, date);
        AssertValue(properties, "day", LogPropertyKind.Date, new DateOnly(2026, 12, 22));
        AssertValue(properties, "time", LogPropertyKind.Time, new TimeOnly(1, 2, 3));
        AssertValue(properties, "duration", LogPropertyKind.Duration, TimeSpan.FromDays(1.5));
        AssertValue(properties, "guid", LogPropertyKind.Guid, guid);
        AssertValue(properties, "text", LogPropertyKind.Text, 12);
        AssertValue(properties, "char", LogPropertyKind.Text, 'c');

        var reader = properties.AsReader();
        Assert.IsTrue(reader.TryGetProperty("null", out var none));
        Assert.AreEqual(LogPropertyKind.Null, none.Kind);
        Assert.IsFalse(none.TryGetValue<int>(out _));
        Assert.IsFalse(reader["text".Length].TryGetValue<int>(out _));
        Assert.IsFalse(reader.TryGetProperty("missing", out _));
    }

    private static void AssertValue<T>(LogProperties properties, string name, LogPropertyKind kind, T expected) where T : ISpanParsable<T>
    {
        Assert.IsTrue(properties.AsReader().TryGetProperty(name, out var property), name);
        Assert.AreEqual(kind, property.Kind, name);
        Assert.IsTrue(property.TryGetValue<T>(out var value), name);
        Assert.AreEqual(expected, value, name);
    }

    [TestMethod]
    public void LogProperties_AddRange_CopiesPayload()
    {
        using var left = new LogProperties { ("A", 1) };
        using var right = new LogProperties { ("B", 2), ("C", "three") };

        left.AddRange(right);
        right.Reset();

        var leftEntries = Read(left);
        Assert.AreEqual(3, leftEntries.Count);
        Assert.AreEqual(("A", "1"), leftEntries[0]);
        Assert.AreEqual(("B", "2"), leftEntries[1]);
        Assert.AreEqual(("C", "three"), leftEntries[2]);
        Assert.AreEqual(0, right.Count);
    }

    [TestMethod]
    public void LogProperties_Reset_ClearsAllValues()
    {
        using var properties = new LogProperties { ("A", 1), ("B", "x") };
        Assert.AreEqual(2, properties.Count);

        properties.Reset();

        Assert.AreEqual(0, properties.Count);
        var entries = Read(properties);
        Assert.AreEqual(0, entries.Count);
    }

    [TestMethod]
    public void LogProperties_GrowsWhenLargeEntriesAreAdded()
    {
        using var properties = new LogProperties();
        var largeText = new string('x', 8_192);
        properties.Add("Large", largeText);
        properties.Add("Tail", "ok");

        var entries = Read(properties);
        Assert.AreEqual(2, entries.Count);
        Assert.AreEqual(("Large", largeText), entries[0]);
        Assert.AreEqual(("Tail", "ok"), entries[1]);
    }

    [TestMethod]
    public void LogProperties_CanBeReusedAfterDispose()
    {
        var properties = new LogProperties { ("A", 1) };
        properties.Dispose();

        properties.Add("B", "two");
        var entries = Read(properties);
        Assert.AreEqual(1, entries.Count);
        Assert.AreEqual(("B", "two"), entries[0]);

        properties.Dispose();
    }

    [TestMethod]
    public void LogProperties_CopiesAliasedValuesAndPayloadWhenGrowing()
    {
        using var properties = new LogProperties { ("head", new string('a', 100)) };
        var value = properties.AsReader()[0].Value;
        properties.Add("copy", value);
        properties.AddRange(properties);
        var entries = Read(properties);
        Assert.HasCount(4, entries);
        Assert.AreEqual(entries[0], entries[2]);
        Assert.AreEqual(entries[1], entries[3]);
        Assert.AreEqual(entries[0].Value, entries[1].Value);
        Assert.AreEqual(100, entries[1].Value.Length);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void LogProperties_DoesNotReadReturnedBufferWhenCopyingAnAlias(bool copyPayload)
    {
        using var properties = new LogProperties { ("head", new string('a', 100)) };
        using var listener = new ReturnedBufferPoisoner<byte>(properties.BufferLength, 0xFF);
        if (copyPayload)
        {
            properties.AddRange(properties);
        }
        else
        {
            properties.Add("copy", properties.AsReader()[0].Value);
        }

        Assert.IsTrue(listener.Poisoned, "The old buffer must have been returned and reused during growth.");
        var entries = Read(properties);
        Assert.HasCount(2, entries);
        Assert.AreEqual(new string('a', 100), entries[1].Value);
    }

    [TestMethod]
    public void NullableBooleans_AndNullLiterals_AreTyped()
    {
        using var properties = new LogProperties { ("true", (bool?)true), ("false", (bool?)false), ("none", (bool?)null), ("literal", null) };
        properties.Add("another", null);
        AssertValue(properties, "true", LogPropertyKind.Boolean, true);
        AssertValue(properties, "false", LogPropertyKind.Boolean, false);
        Assert.AreEqual(LogPropertyKind.Null, properties.AsReader()[2].Kind);
        Assert.AreEqual(LogPropertyKind.Null, properties.AsReader()[3].Kind);
        Assert.AreEqual(LogPropertyKind.Null, properties.AsReader()[4].Kind);
    }

    private static List<(string Name, string Value)> Read(LogProperties properties)
    {
        var list = new List<(string Name, string Value)>();
        foreach (var property in properties)
        {
            list.Add((property.Name.ToString(), property.Value.ToString()));
        }

        return list;
    }

}
