// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Globalization;
using XenoAtom.Logging.Helpers;

namespace XenoAtom.Logging.Tests;

[TestClass]
public class LoggerMarkupExtensionsTests
{
    [TestInitialize]
    public void Initialize() => LogManager.Shutdown();

    [TestCleanup]
    public void Cleanup() => LogManager.Shutdown();

    [TestMethod]
    public void InterpolatedValues_AreEscapedInTheText_AndNotInTheProperties()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.CaptureInterpolatedValues = true);

        var user = "[red]x[/]";
        logger.InfoMarkup($"[green]user[/] {user} {"[b]"u8}");

        var message = writer.Messages.Single();
        Assert.IsTrue(message.IsMarkup);
        Assert.AreEqual("[green]user[/] [[red]]x[[/]] [[b]]", message.Text);
        StringAssert.StartsWith(message.Properties, "user=[red]x[/]");
    }

    [TestMethod]
    public void FailingValues_DoNotMakeLogCallsThrow()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);

        logger.WarnMarkup($"[red]{1:Q}[/] {2}");
        logger.LogMarkup(LogLevel.Error, $"[red]{1:Q}[/] {2}");

        foreach (var message in writer.Messages)
        {
            Assert.AreEqual("[red]<format error: FormatException>[/] 2", message.Text);
        }

        Assert.HasCount(2, writer.Messages);
    }

    [TestMethod]
    public void Values_UseTheInvariantCulture()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
        try
        {
            logger.InfoMarkup($"[bold]{1.5}[/]");
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }

        Assert.AreEqual("[bold]1.5[/]", writer.Messages.Single().Text);
    }

    [TestMethod]
    public void Values_AreNotEvaluated_WhenTheLevelIsDisabled()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.RootLogger.MinimumLevel = LogLevel.Warn);

        var evaluated = 0;
        logger.InfoMarkup($"[green]{++evaluated}[/]");
        logger.LogMarkup(LogLevel.Info, $"[green]{++evaluated}[/]");
        logger.LogMarkup(LogLevel.None, $"[green]{++evaluated}[/]");
        logger.LogMarkup(LogLevel.All, "text");
        Assert.AreEqual(0, evaluated);
        Assert.IsEmpty(writer.Messages);

        logger.WarnMarkup($"[green]{++evaluated}[/]");
        Assert.AreEqual(1, evaluated);
        Assert.HasCount(1, writer.Messages);
    }

    [TestMethod]
    public void AllArguments_AreGivenToTheMessage()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        var eventId = new LogEventId(7, "Evt");
        var attachment = new object();
        using var properties = new LogProperties { ("id", 42) };

        logger.ErrorMarkup(eventId, attachment, properties, "[red]a[/]");
        logger.ErrorMarkup(eventId, attachment, properties, $"[red]{'a'}[/]");
        logger.LogMarkup(LogLevel.Error, eventId, attachment, properties, "[red]a[/]");
        logger.LogMarkup(LogLevel.Error, eventId, attachment, properties, $"[red]{'a'}[/]");

        Assert.HasCount(4, writer.Messages);
        foreach (var message in writer.Messages)
        {
            Assert.AreEqual(new CapturedMessage(LogLevel.Error, eventId, attachment, "[red]a[/]", "id=42", true), message);
        }

        // A single extra argument goes to the right place
        writer.Messages.Clear();
        logger.InfoMarkup(eventId, "a");
        logger.InfoMarkup(attachment, "a");
        logger.InfoMarkup(properties, "a");
        logger.InfoMarkup(null, $"{"a"}");
        CollectionAssert.AreEqual(
            new[]
            {
                new CapturedMessage(LogLevel.Info, eventId, null, "a", "", true),
                new CapturedMessage(LogLevel.Info, default, attachment, "a", "", true),
                new CapturedMessage(LogLevel.Info, default, null, "a", "id=42", true),
                new CapturedMessage(LogLevel.Info, default, null, "a", "", true)
            },
            writer.Messages);
    }

    [TestMethod]
    public void ConstantInterpolations_StillEscapeValues()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        logger.InfoMarkup($"{"[red]"}");
        logger.InfoMarkup("attachment", $"{"[red]"}");
        logger.LogMarkup(LogLevel.Info, $"{"[red]"}");

        Assert.HasCount(3, writer.Messages);
        foreach (var message in writer.Messages)
        {
            Assert.AreEqual("[[red]]", message.Text);
        }
        Assert.AreEqual("attachment", writer.Messages[1].Attachment);
    }

    [TestMethod]
    public void Value_CanBeTheStyleOfATag_ButCannotAddAnotherTag()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        logger.InfoMarkup($"[{"green"}]ready[/]");
        logger.InfoMarkup($"[{"green]x[/][red"}]ready[/]");

        Assert.AreEqual("[green]ready[/]", writer.Messages[0].Text);
        Assert.AreEqual("[green]]x[[/]][[red]ready[/]", writer.Messages[1].Text);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void FormattedValues_ReturnTheMessage_WhenFormattingFails(bool captureValues)
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.CaptureInterpolatedValues = captureValues);
        var thread = LogThreadState.Current;
        var expected = thread.RentMessage();
        thread.ReturnMessage(expected);

        logger.InfoMarkup($"[green]{new FailingValue()}[/] tail");

        Assert.AreEqual("[green]<format error: InvalidOperationException>[/] tail", writer.Messages.Single().Text);
        var returned = thread.RentMessage();
        try
        {
            Assert.AreSame(expected, returned);
            Assert.IsEmpty(returned.Text.ToString());
        }
        finally
        {
            thread.ReturnMessage(returned);
        }
    }

    [TestMethod]
    [DataRow(-12)]
    [DataRow(0)]
    [DataRow(12)]
    public void AllValuePaths_EscapeBracketsAfterAlignmentAndCapture(int alignment)
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.CaptureInterpolatedValues = true);
        using var builder = new LogMessageBuilder(logger, LogLevel.Info, default, null, null, isMarkup: true);
        builder.AppendFormatted("[é]", alignment, name: "text");
        builder.AppendLiteral("|");
        builder.AppendFormatted("[é]".AsSpan(), alignment, name: "span");
        builder.AppendLiteral("|");
        builder.AppendFormatted("[é]"u8, alignment, name: "utf8");
        builder.AppendLiteral("|");
        builder.AppendFormatted(1, alignment, "'['0']'", name: "number");
        builder.AppendLiteral("|");
        builder.AppendFormatted('[', alignment, name: "character");
        builder.AppendLiteral("|");
        builder.AppendFormatted(new BracketValue(), alignment, name: "custom");
        builder.Log();

        var text = writer.Messages.Single().Text;
        var stripped = new char[text.Length];
        var expected = new[] { "[é]", "[é]", "[é]", "[1]", "[", "[custom]" }
            .Select(value => alignment < 0 ? value.PadRight(-alignment) : value.PadLeft(alignment));
        Assert.AreEqual(string.Join('|', expected), new string(stripped.AsSpan(0, MarkupStripper.Strip(text, stripped))));
        Assert.AreEqual("text=[é] span=[é] utf8=[é] number=1 character=[ custom=[custom]", writer.Messages[0].Properties);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void MarkupCalls_DoNotAllocateAfterWarmup(bool captureValues)
    {
        LogManager.Initialize(new LogManagerConfig
        {
            CaptureInterpolatedValues = captureValues,
            RootLogger = { MinimumLevel = LogLevel.Trace, Writers = { new NullWriter() } }
        });
        var logger = LogManager.GetLogger("Tests.Markup.Allocations");
        for (var i = 0; i < 100; i++) LogValues();
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1000; i++) LogValues();
        Assert.AreEqual(0L, GC.GetAllocatedBytesForCurrentThread() - before);

        void LogValues()
        {
            logger.InfoMarkup($"[green]{1:D2} {2.5} {"[text]"} {"[utf8]"u8} {true} {DayOfWeek.Friday} {'['}[/]");
            logger.LogMarkup(LogLevel.Info, $"{(int?)1} {(bool?)false} {(DayOfWeek?)DayOfWeek.Friday} {(char?)']'} {null}");
            logger.InfoMarkup($"{"[constant]"}");
        }
    }

    private readonly struct BracketValue : ISpanFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => throw new InvalidOperationException("Must use TryFormat.");

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            const string text = "[custom]";
            charsWritten = text.Length;
            return text.AsSpan().TryCopyTo(destination);
        }
    }

    private sealed class NullWriter : LogWriter
    {
        protected override void Log(LogMessage logMessage) { }
    }

    private readonly struct FailingValue : ISpanFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => throw new InvalidOperationException();

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
            => throw new InvalidOperationException();
    }

    private static Logger Start(CaptureWriter writer, Action<LogManagerConfig>? configure = null)
    {
        var config = new LogManagerConfig { RootLogger = { MinimumLevel = LogLevel.Trace, Writers = { writer } } };
        configure?.Invoke(config);
        LogManager.Initialize(config);
        return LogManager.GetLogger("Tests.Markup");
    }

    private sealed record CapturedMessage(LogLevel Level, LogEventId EventId, object? Attachment, string Text, string Properties, bool IsMarkup);

    private sealed class CaptureWriter : LogWriter
    {
        public List<CapturedMessage> Messages { get; } = [];

        protected override void Log(LogMessage logMessage)
        {
            var properties = new List<string>();
            foreach (var property in logMessage.Properties)
            {
                properties.Add($"{property.Name}={property.Value}");
            }

            Messages.Add(new CapturedMessage(logMessage.Level, logMessage.EventId, logMessage.Attachment, logMessage.Text.ToString(), string.Join(' ', properties), logMessage.IsMarkup));
        }
    }
}
