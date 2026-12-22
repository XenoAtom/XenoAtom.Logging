// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Globalization;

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
