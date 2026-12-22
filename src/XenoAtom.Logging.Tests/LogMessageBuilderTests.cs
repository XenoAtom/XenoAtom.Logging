// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Net;

namespace XenoAtom.Logging.Tests;

[TestClass]
public class LogMessageBuilderTests
{
    [TestInitialize]
    public void Initialize() => LogManager.Shutdown();

    [TestCleanup]
    public void Cleanup() => LogManager.Shutdown();

    [TestMethod]
    public void Builder_LogsTextAndProperties()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);

        var builder = new LogMessageBuilder(logger, LogLevel.Warn, new LogEventId(3, "Evt"), "attached", "template");
        Assert.IsTrue(builder.IsEnabled);
        builder.AppendLiteral("a");
        builder.AppendLiteral("é"u8);
        builder.AppendFormatted("b", alignment: 3);
        builder.AppendFormatted(7, alignment: -3, format: "D2");
        builder.AppendProperty("hex", 255, format: "X");
        builder.AppendProperty("none", (int?)null);
        builder.AppendProperty("flag", true);
        builder.AddProperty("span", "xyz".AsSpan(1));
        using (var more = new LogProperties { ("more", 1L) })
        {
            builder.AddProperties(more);
        }

        Assert.IsEmpty(writer.Messages);
        builder.Log();
        builder.Log();
        Assert.IsFalse(builder.IsEnabled);
        builder.AppendLiteral("ignored");

        var message = writer.Messages.Single();
        Assert.AreEqual("aé  b07 FFTrue", message.Text);
        Assert.AreEqual("hex=255:Integer none=null:Null flag=True:Boolean span=yz:Text more=1:Integer", message.Properties);
        Assert.AreEqual("template", message.Template);
        Assert.AreEqual("attached", message.Attachment);
    }

    [TestMethod]
    public void Builder_KeepsUnnamedPropertiesForEveryValueKind()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        using var builder = new LogMessageBuilder(logger, LogLevel.Info);
        builder.AppendProperty("", 42);
        builder.AppendProperty("", (int?)null);
        builder.AppendProperty("", true);
        builder.AppendProperty("", "text");
        builder.AppendProperty("", (ISpanFormattable)1.5);
        builder.Log();
        Assert.AreEqual("=42:Integer =null:Null =True:Boolean =text:Text =1.5:FloatingPoint", writer.Messages.Single().Properties);
        Assert.IsFalse(builder.IsEnabled);
    }

    [TestMethod]
    public void Builder_DoesNothing_WhenLevelIsDisabled()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.RootLogger.MinimumLevel = LogLevel.Warn);

        var builder = new LogMessageBuilder(logger, LogLevel.Info);
        Assert.IsFalse(builder.IsEnabled);
        builder.AppendLiteral("text");
        builder.AppendFormatted(1);
        builder.AddProperty("a", 1);
        builder.Log();

        Assert.IsEmpty(writer.Messages);
    }

    [TestMethod]
    public void Log_WithLevel_LogsAtLevel()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.RootLogger.MinimumLevel = LogLevel.Info);
        using var properties = new LogProperties { ("id", 1) };

        foreach (var level in new[] { LogLevel.Debug, LogLevel.Info, LogLevel.Error })
        {
            logger.Log(level, "text");
            logger.Log(level, $"value {42}");
            logger.Log(level, properties, $"value {42}");
        }

        CollectionAssert.AreEqual(
            new[] { "Info text ", "Info value 42 ", "Info value 42 id=1:Integer", "Error text ", "Error value 42 ", "Error value 42 id=1:Integer" },
            writer.Messages.Select(static x => $"{x.Level} {x.Text} {x.Properties}").ToArray());

        // These are not levels of messages
        logger.Log(LogLevel.All, "all");
        logger.Log(LogLevel.None, "none");
        logger.Log((LogLevel)100, "unknown");
        logger.Log((LogLevel)(-1), "negative");
        Assert.HasCount(6, writer.Messages);
    }

    [TestMethod]
    public void InterpolatedValues_AreProperties_OnlyWhenEnabled()
    {
        var writer = new CaptureWriter();
        var userId = 42;
        string? name = null;
        var date = new DateTime(2026, 12, 22, 1, 2, 3, DateTimeKind.Utc);

        Start(writer).Info($"User {userId}");
        Start(writer, config => config.CaptureInterpolatedValues = true).Info($"User {userId:X4} {name}{"utf8"u8} at {date:yyyy}");

        Assert.AreEqual("", writer.Messages[0].Properties);
        Assert.AreEqual("User 002A utf8 at 2026", writer.Messages[1].Text);
        Assert.AreEqual("userId=42:Integer name=null:Null \"utf8\"u8=utf8:Text date=2026-12-22T01:02:03.0000000Z:DateTime", writer.Messages[1].Properties);
    }

    [TestMethod]
    public void InterpolatedValues_AcceptSpanFormattableObjects()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        IPAddress? missing = null;

        logger.Info($"From {IPAddress.Loopback} to {missing}. {DayOfWeek.Friday} {new Version(1, 2),5}");

        Assert.AreEqual("From 127.0.0.1 to . Friday   1.2", writer.Messages[0].Text);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(12)]
    [DataRow(-12)]
    public void CapturedUtf8_PreservesWhitespace(int alignment)
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.CaptureInterpolatedValues = true);
        var builder = new LogMessageBuilder(logger, LogLevel.Info);
        builder.AppendFormatted(" é "u8, alignment, name: "value");
        builder.Log();

        Assert.AreEqual("value= é :Text", writer.Messages.Single().Properties);
        Assert.AreEqual(alignment > 0 ? " é ".PadLeft(alignment) : " é ".PadRight(-alignment), writer.Messages[0].Text);
    }

    [TestMethod]
    public async Task DisposingInheritedScope_DoesNotEndParentScope()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        using var properties = new LogProperties { ("outer", 1) };
        var scope = logger.BeginScope(properties);
        try
        {
            await Task.Run(() =>
            {
                scope.Dispose();
                logger.Info("child");
            });
            logger.Info("parent");
        }
        finally
        {
            scope.Dispose();
        }
        logger.Info("after");

        CollectionAssert.AreEqual(
            new[] { "child|", "parent|outer=1:Integer", "after|" },
            writer.Messages.Select(static x => $"{x.Text}|{x.Scopes}").ToArray());
    }

    [TestMethod]
    public void FailingValues_DoNotMakeLogCallsThrow()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        using var properties = new LogProperties { ("bad", new FailingValue()), ("good", 1) };

        logger.Info(properties, $"[{new FailingValue()}] [{42:Q}] [{1}]");

        Assert.AreEqual("[<format error: InvalidOperationException>] [<format error: FormatException>] [1]", writer.Messages[0].Text);
        Assert.AreEqual("bad=<format error: InvalidOperationException>:Text good=1:Integer", writer.Messages[0].Properties);
    }

    [TestMethod]
    public void CapturedInterfaceValues_KeepTheirRuntimeKind()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.CaptureInterpolatedValues = true);
        ISpanFormattable number = 42;
        ISpanFormattable date = new DateOnly(2026, 12, 22);
        logger.Info($"{number:X} {date:yyyy}");
        Assert.AreEqual("2A 2026", writer.Messages.Single().Text);
        Assert.AreEqual("number=42:Integer date=2026-12-22:Date", writer.Messages[0].Properties);
    }

    [TestMethod]
    public void Builder_DisposeReturnsMessageExactlyOnce()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        var thread = LogThreadState.Current;
        var expected = thread.RentMessage();
        thread.ReturnMessage(expected);

        var builder = new LogMessageBuilder(logger, LogLevel.Info);
        builder.AppendLiteral("abandoned");
        builder.Dispose();
        builder.Dispose();
        builder.Log();
        Assert.IsFalse(builder.IsEnabled);
        Assert.IsEmpty(writer.Messages);

        var first = thread.RentMessage();
        var second = thread.RentMessage();
        try
        {
            Assert.AreSame(expected, first);
            Assert.AreNotSame(first, second);
            Assert.AreEqual(0, first.Text.Length);
        }
        finally
        {
            thread.ReturnMessage(first);
            thread.ReturnMessage(second);
        }
    }

    [TestMethod]
    [DataRow("dispose")]
    [DataRow("exception")]
    [DataRow("shutdown")]
    public void Builder_ReturnsAnUnsubmittedAsyncMessageToItsOriginPool(string completion)
    {
        LogManager.InitializeForAsync(new LogManagerConfig
        {
            RootLogger = { MinimumLevel = LogLevel.Trace, Writers = { new NullWriter() } }
        });
        var logger = LogManager.GetLogger("Tests.Builder.AsyncPool");
        var processor = logger.State!.Processor;
        var thread = LogThreadState.Current;
        Assert.IsTrue(processor.TryRent(thread, LogLevel.Info, LoggerOverflowMode.Drop, out var expected));
        processor.ReturnUnsubmitted(thread, expected!);

        try
        {
            using var builder = new LogMessageBuilder(logger, LogLevel.Info, default, null, null, isMarkup: true);
            builder.AppendLiteral("[green]unfinished");
            if (completion == "exception") throw new InvalidOperationException("Caller expression failed.");
            if (completion == "shutdown")
            {
                LogManager.Shutdown();
                builder.Log();
            }
        }
        catch (InvalidOperationException) when (completion == "exception")
        {
        }

        Assert.IsTrue(processor.TryRent(thread, LogLevel.Info, LoggerOverflowMode.Drop, out var returned));
        try
        {
            Assert.AreSame(expected, returned);
            Assert.AreEqual(0, returned!.Text.Length);
        }
        finally
        {
            processor.ReturnUnsubmitted(thread, returned!);
        }
    }

    [TestMethod]
    public void Builder_GrowsTextAndPropertiesWithoutLosingPrefixes()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.CaptureInterpolatedValues = true);
        var large = new string('x', 8192);
        using var builder = new LogMessageBuilder(logger, LogLevel.Info);
        builder.AppendLiteral("prefix:");
        builder.AppendFormatted(new LargeValue(), name: "large");
        builder.AppendProperty("tail", 123);
        builder.Log();
        Assert.AreEqual("prefix:" + large + "123", writer.Messages.Single().Text);
        Assert.AreEqual("large=" + large + ":Text tail=123:Integer", writer.Messages[0].Properties);
    }

    [TestMethod]
    public void TextGrowth_DoesNotReadAnAliasedReturnedBuffer()
    {
        var logger = Start(new NullWriter());
        var message = logger.TryCreateMessage(LogLevel.Info, default, null, default, null, false, 8192)!;
        try
        {
            var text = new string('a', 5000);
            message.AppendText(text);
            using var listener = new ReturnedBufferPoisoner<char>(8192, '\uFFFF');
            message.AppendText(message.Text);
            Assert.IsTrue(listener.Poisoned);
            Assert.AreEqual(text + text, message.Text.ToString());
        }
        finally
        {
            message.LoggingThread.ReturnMessage(message);
        }
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(int.MaxValue)]
    public void InvalidFormattedLengths_AreContained(int length)
    {
        var writer = new CaptureWriter();
        var logger = Start(writer, config => config.CaptureInterpolatedValues = true);
        logger.Info($"[{new InvalidLengthValue(length)}]");
        Assert.AreEqual("[<format error: FormatException>]", writer.Messages.Single().Text);
        StringAssert.Contains(writer.Messages[0].Properties, "<format error: FormatException>:Text");
    }

    [TestMethod]
    public void MonotonicTime_IsSet_OnlyWhenEnabled()
    {
        var writer = new CaptureWriter();
        Start(writer).Info("without");
        var logger = Start(writer, config => config.IncludeMonotonicTime = true);
        logger.Info("first");
        logger.Info("second");

        Assert.IsNull(writer.Messages[0].MonotonicTime);
        Assert.IsNotNull(writer.Messages[1].MonotonicTime);
        Assert.IsTrue(writer.Messages[2].MonotonicTime >= writer.Messages[1].MonotonicTime);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void FailingClock_DoesNotLoseMessageOrThrow(bool failTimestamp)
    {
        var writer = new CaptureWriter();
        var errors = new List<LogError>();
        var logger = Start(writer, config =>
        {
            config.TimeProvider = new FailingTimeProvider(failTimestamp);
            config.IncludeMonotonicTime = true;
            config.ErrorHandler = errors.Add;
        });
        logger.Info($"value {42}");
        Assert.AreEqual("value 42", writer.Messages.Single().Text);
        Assert.IsNull(writer.Messages[0].MonotonicTime);
        Assert.HasCount(1, errors);
        Assert.AreEqual(LogErrorKind.Internal, errors[0].Kind);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void LogCalls_DoNotAllocate(bool captureValues)
    {
        var logger = Start(new NullWriter(), config => config.CaptureInterpolatedValues = captureValues);
        using var scopeProperties = new LogProperties { ("scope", 1) };
        using var scope = logger.BeginScope(scopeProperties);
        var date = new DateTime(2026, 12, 22);
        var values = new (string Name, Action Log)[]
        {
            ("text", () => logger.Info("text")),
            ("interpolated", () => logger.Info($"values {1} {2.5} {"text"} {true} {date:O}")),
            ("enum", () => logger.Info($"value {DayOfWeek.Friday}")),
            ("nullable boolean", () => logger.Info($"value {(bool?)true} {(bool?)null}")),
            ("properties", () =>
            {
                using var properties = new LogProperties { ("id", 1), ("day", DayOfWeek.Friday), ("name", "Ada"), ("date", date) };
                logger.Info(properties, "text");
            }),
            ("builder", () =>
            {
                var builder = new LogMessageBuilder(logger, LogLevel.Info);
                builder.AppendProperty("id", 42);
                builder.AddProperty("ratio", 0.5);
                builder.Log();
            }),
            ("captured markup", () =>
            {
                using var builder = new LogMessageBuilder(logger, LogLevel.Info, default, null, null, isMarkup: true);
                builder.AppendProperty("id", 42);
                builder.AppendProperty("name", "[a]");
                builder.Log();
            }),
        };

        foreach (var (name, log) in values)
        {
            for (var i = 0; i < 100; i++)
            {
                log();
            }

            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 0; i < 1000; i++)
            {
                log();
            }

            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.IsLessThan(1000, allocated, $"{name}: {allocated} bytes for 1000 messages");
        }
    }

    [TestMethod]
    public async Task Scopes_FlowToChildTasks_AndStayUnchanged()
    {
        var writer = new CaptureWriter();
        var logger = Start(writer);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Task child;

        var outerProperties = new LogProperties { ("outer", 1) };
        using (logger.BeginScope(outerProperties))
        {
            // The scope has its own copy
            outerProperties.Dispose();
            child = Task.Run(async () =>
            {
                using (logger.BeginScope(new LogProperties { ("inner", 2) }))
                {
                    await release.Task;
                    logger.Info("child");
                }

                logger.Info("child after inner");
            });
            logger.Info("parent");
        }

        logger.Info("parent after outer");
        release.SetResult();
        await child;

        CollectionAssert.AreEquivalent(
            new[] { "parent|outer=1:Integer", "parent after outer|", "child|outer=1:Integer|inner=2:Integer", "child after inner|outer=1:Integer" },
            writer.Messages.Select(static x => $"{x.Text}|{x.Scopes}").ToArray());
    }

    private static Logger Start(LogWriter writer, Action<LogManagerConfig>? configure = null)
    {
        LogManager.Shutdown();
        var config = new LogManagerConfig { RootLogger = { MinimumLevel = LogLevel.Trace, Writers = { writer } } };
        configure?.Invoke(config);
        LogManager.Initialize(config);
        return LogManager.GetLogger("Tests.Builder");
    }

    private readonly struct FailingValue : ISpanFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => throw new InvalidOperationException();

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
            => throw new InvalidOperationException();
    }

    private readonly struct LargeValue : ISpanFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => throw new InvalidOperationException("Must use TryFormat.");

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            charsWritten = 0;
            if (destination.Length < 8192) return false;
            destination[..8192].Fill('x');
            charsWritten = 8192;
            return true;
        }
    }

    private readonly struct InvalidLengthValue(int length) : ISpanFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => throw new InvalidOperationException();

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            charsWritten = length;
            return true;
        }
    }

    private sealed class FailingTimeProvider(bool failTimestamp) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => failTimestamp ? base.GetUtcNow() : throw new InvalidOperationException("UTC clock failed");

        public override long GetTimestamp() => throw new InvalidOperationException("Monotonic clock failed");
    }

    private sealed class NullWriter : LogWriter
    {
        protected override void Log(LogMessage logMessage)
        {
        }
    }

    private sealed class CaptureWriter : LogWriter
    {
        public List<CapturedMessage> Messages { get; } = [];

        protected override void Log(LogMessage logMessage)
        {
            var scopes = new List<string>();
            for (var i = 0; i < logMessage.Scope.Count; i++)
            {
                scopes.Add(Describe(logMessage.Scope[i]));
            }

            lock (Messages)
            {
                Messages.Add(new CapturedMessage(
                    logMessage.Level,
                    logMessage.Text.ToString(),
                    Describe(logMessage.Properties),
                    string.Join('|', scopes),
                    logMessage.MessageTemplate,
                    logMessage.Attachment,
                    logMessage.MonotonicTime));
            }
        }

        private static string Describe(LogPropertiesReader properties)
        {
            var list = new List<string>();
            foreach (var property in properties)
            {
                list.Add($"{property.Name}={property.Value}:{property.Kind}");
            }

            return string.Join(' ', list);
        }
    }

    private sealed record CapturedMessage(
        LogLevel Level,
        string Text,
        string Properties,
        string Scopes,
        string? Template,
        object? Attachment,
        TimeSpan? MonotonicTime);
}
