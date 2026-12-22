// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Collections.Immutable;
using System.Reflection;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using XenoAtom.Logging.Generators;

namespace XenoAtom.Logging.Tests;

[TestClass]
public class LogMethodGeneratorTests
{
    [TestInitialize]
    public void Initialize()
    {
        LogManager.Shutdown();
    }

    [TestCleanup]
    public void Cleanup()
    {
        LogManager.Shutdown();
    }

    [TestMethod]
    public void Generator_EmitsImplementation_ForAttributedMethod()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "User {userId} connected")]
                public static partial void UserConnected(Logger logger, int userId);
            }
            """);

        var driver = RunGenerator(compilation, out var outputCompilation, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(outputCompilation);

        var generated = GetGeneratedSource(driver);
        Assert.IsTrue(generated.Contains("new global::XenoAtom.Logging.LogMessageBuilder(logger, global::XenoAtom.Logging.LogLevel.Info", StringComparison.Ordinal));
        Assert.IsTrue(generated.Contains("AppendProperty(\"userId\", userId)", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Generator_EmitsImplementation_ForMarkupAttributedMethod()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethodMarkup(LogLevel.Info, "[green]User {userId}[/] connected")]
                public static partial void UserConnected(Logger logger, int userId);
            }
            """);

        var driver = RunGenerator(compilation, out var outputCompilation, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(outputCompilation);

        var generated = GetGeneratedSource(driver);
        Assert.IsTrue(generated.Contains("new global::XenoAtom.Logging.LogMessageBuilder(logger, global::XenoAtom.Logging.LogLevel.Info", StringComparison.Ordinal));
        Assert.IsTrue(generated.Contains("isMarkup: true", StringComparison.Ordinal));
        Assert.IsTrue(generated.Contains("AppendProperty(\"userId\", userId)", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Generator_EmitsEventIdExceptionAndPropertiesPath()
    {
        var compilation = CreateCompilation(
            """
            using System;
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Error, "Failure for {id}", EventId = 42, EventName = "FailureEvent")]
                public static partial void Failure(Logger logger, Exception exception, LogProperties properties, int id);
            }
            """);

        var driver = RunGenerator(compilation, out var outputCompilation, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(outputCompilation);

        var generated = GetGeneratedSource(driver);
        Assert.IsTrue(generated.Contains("new global::XenoAtom.Logging.LogEventId(42, \"FailureEvent\")", StringComparison.Ordinal));
        Assert.IsTrue(generated.Contains("exception, \"Failure for {id}\"", StringComparison.Ordinal));
        Assert.IsTrue(generated.Contains("AddProperties(properties)", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Generator_EmitsMarkupEventIdExceptionAndPropertiesPath()
    {
        var compilation = CreateCompilation(
            """
            using System;
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethodMarkup(LogLevel.Error, "[red]Failure for {id}[/]", EventId = 42, EventName = "FailureEvent")]
                public static partial void Failure(Logger logger, Exception exception, LogProperties properties, int id);
            }
            """);

        var driver = RunGenerator(compilation, out var outputCompilation, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(outputCompilation);

        var generated = GetGeneratedSource(driver);
        Assert.IsTrue(generated.Contains("new global::XenoAtom.Logging.LogEventId(42, \"FailureEvent\")", StringComparison.Ordinal));
        Assert.IsTrue(generated.Contains("new global::XenoAtom.Logging.LogMessageBuilder(logger, global::XenoAtom.Logging.LogLevel.Error", StringComparison.Ordinal));
        Assert.IsTrue(generated.Contains("AddProperties(properties)", StringComparison.Ordinal));
        Assert.IsTrue(generated.Contains("exception, null, isMarkup: true", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Analyzer_ReportsAllocationRisk_ForObjectPlaceholder()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "Payload {payload}")]
                private static partial void Payload(Logger logger, object payload);
            }
            """);

        var analyzer = new LogMethodAllocationAnalyzer();
        var diagnostics = compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(analyzer)).GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
        Assert.IsTrue(diagnostics.Any(static d => d.Id == "XLG0100"));
    }

    [TestMethod]
    [DataRow("", 1)]
    [DataRow(", CaptureParameters = false", 0)]
    public void Analyzer_ReportsAllocationRisk_ForCapturedObjectOnly(string options, int expectedCount)
    {
        var compilation = CreateCompilation(
            $$"""
            using System;
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "Payload"{{options}})]
                private static partial void Payload(Logger logger, Exception? error, LogProperties properties, object payload, int count);
            }
            """);

        var analyzer = new LogMethodAllocationAnalyzer();
        var diagnostics = compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(analyzer)).GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
        Assert.AreEqual(expectedCount, diagnostics.Count(static d => d.Id == "XLG0100"));
    }

    [TestMethod]
    public void Analyzer_ReportsAllocationRisk_ForObjectPlaceholder_WithMarkupAttribute()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethodMarkup(LogLevel.Info, "Payload {payload}")]
                private static partial void Payload(Logger logger, object payload);
            }
            """);

        var analyzer = new LogMethodAllocationAnalyzer();
        var diagnostics = compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(analyzer)).GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
        Assert.IsTrue(diagnostics.Any(static d => d.Id == "XLG0100"));
    }

    [TestMethod]
    public void Generator_ReportsInvalidMethodSignatureDiagnostic()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "Message")]
                private partial void NotStatic(Logger logger);
            }
            """);

        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0001");
    }

    [TestMethod]
    public void Generator_ReportsInvalidLogLevelDiagnostic()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod((LogLevel)999, "Message")]
                private static partial void InvalidLevel(Logger logger);
            }
            """);

        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0002");
    }

    [TestMethod]
    public void Generator_ReportsTemplateParseDiagnostic()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "User {userId")]
                private static partial void InvalidTemplate(Logger logger, int userId);
            }
            """);

        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0003");
    }

    [TestMethod]
    public void Generator_ReportsTemplateParameterNotFoundDiagnostic()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "User {missing}")]
                private static partial void MissingPlaceholder(Logger logger, int userId);
            }
            """);

        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0004");
    }

    [TestMethod]
    public void Generator_ReportsDiagnostic_WhenBothLogMethodAttributesAreApplied()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "User {userId}")]
                [LogMethodMarkup(LogLevel.Info, "[green]User {userId}[/]")]
                private static partial void User(Logger logger, int userId);
            }
            """);

        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0001");
    }

    [TestMethod]
    public void Generator_ReportsDiagnostic_WhenMarkupSupportPackageIsMissing()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethodMarkup(LogLevel.Info, "[green]User {userId}[/]")]
                private static partial void User(Logger logger, int userId);
            }
            """,
            includeTerminalReference: false);

        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0005");
    }

    [TestMethod]
    public void GeneratedMethod_ExecutesAtRuntime()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "User {userId} connected")]
                public static partial void UserConnected(Logger logger, int userId);
            }

            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger, int userId)
                {
                    GeneratedLogs.UserConnected(logger, userId);
                }
            }
            """);

        var driver = RunGenerator(compilation, out var outputCompilation, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(outputCompilation);
        Assert.IsNotNull(GetGeneratedSource(driver));

        var runtimeAssembly = EmitAssembly(outputCompilation);
        var invokerType = runtimeAssembly.GetType("Demo.RuntimeInvoker");
        Assert.IsNotNull(invokerType);
        var invokeMethod = invokerType!.GetMethod("Invoke", BindingFlags.Public | BindingFlags.Static);
        Assert.IsNotNull(invokeMethod);

        var writer = new RuntimeCaptureWriter();
        var config = new LogManagerConfig
        {
            RootLogger =
            {
                MinimumLevel = LogLevel.Trace,
                Writers =
                {
                    writer
                }
            }
        };

        LogManager.Shutdown();
        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.Generated.Runtime");

        invokeMethod!.Invoke(null, [logger, 42]);

        LogManager.Shutdown();
        Assert.AreEqual(1, writer.Messages.Count);
        Assert.AreEqual("User 42 connected", writer.Messages[0].Text);
        Assert.IsFalse(writer.Messages[0].IsMarkup);
    }

    [TestMethod]
    public void GeneratedMarkupMethod_ExecutesAtRuntime_WithMarkupFlag()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethodMarkup(LogLevel.Info, "[green]User {userId} connected[/]")]
                public static partial void UserConnected(Logger logger, int userId);
            }

            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger, int userId)
                {
                    GeneratedLogs.UserConnected(logger, userId);
                }
            }
            """);

        var driver = RunGenerator(compilation, out var outputCompilation, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(outputCompilation);
        Assert.IsNotNull(GetGeneratedSource(driver));

        var runtimeAssembly = EmitAssembly(outputCompilation);
        var invokerType = runtimeAssembly.GetType("Demo.RuntimeInvoker");
        Assert.IsNotNull(invokerType);
        var invokeMethod = invokerType!.GetMethod("Invoke", BindingFlags.Public | BindingFlags.Static);
        Assert.IsNotNull(invokeMethod);

        var writer = new RuntimeCaptureWriter();
        var config = new LogManagerConfig
        {
            RootLogger =
            {
                MinimumLevel = LogLevel.Trace,
                Writers =
                {
                    writer
                }
            }
        };

        LogManager.Shutdown();
        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.Generated.Runtime.Markup");

        invokeMethod!.Invoke(null, [logger, 42]);

        LogManager.Shutdown();
        Assert.AreEqual(1, writer.Messages.Count);
        Assert.AreEqual("[green]User 42 connected[/]", writer.Messages[0].Text);
        Assert.IsTrue(writer.Messages[0].IsMarkup);
    }

    [TestMethod]
    public void GeneratedMarkupMethod_EscapesInterpolatedArgumentsAtRuntime()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethodMarkup(LogLevel.Info, "[green]User {userInput} connected[/]")]
                public static partial void UserConnected(Logger logger, string userInput);
            }

            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger, string userInput)
                {
                    GeneratedLogs.UserConnected(logger, userInput);
                }
            }
            """);

        var driver = RunGenerator(compilation, out var outputCompilation, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(outputCompilation);
        Assert.IsNotNull(GetGeneratedSource(driver));

        var runtimeAssembly = EmitAssembly(outputCompilation);
        var invokerType = runtimeAssembly.GetType("Demo.RuntimeInvoker");
        Assert.IsNotNull(invokerType);
        var invokeMethod = invokerType!.GetMethod("Invoke", BindingFlags.Public | BindingFlags.Static);
        Assert.IsNotNull(invokeMethod);

        var writer = new RuntimeCaptureWriter();
        var config = new LogManagerConfig
        {
            RootLogger =
            {
                MinimumLevel = LogLevel.Trace,
                Writers =
                {
                    writer
                }
            }
        };

        LogManager.Shutdown();
        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.Generated.Runtime.Markup.Escape");

        invokeMethod!.Invoke(null, [logger, "[red]INJECT[/]"]);

        LogManager.Shutdown();
        Assert.AreEqual(1, writer.Messages.Count);
        Assert.AreEqual("[green]User [[red]]INJECT[[/]] connected[/]", writer.Messages[0].Text);
        Assert.IsTrue(writer.Messages[0].IsMarkup);
    }

    [TestMethod]
    public void GeneratedMethods_AddParametersAsTypedProperties()
    {
        var messages = InvokeGenerated(
            """
            using System;
            using XenoAtom.Logging;

            namespace Demo;

            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Warn, "Disk {Path} at {usage,6:F1}% ({usage}) {{raw}} {isFull}", EventId = 7)]
                public static partial void Disk(Logger logger, Exception? error, string path, double usage, bool isFull, int? retries, LogProperties extra);

                [LogMethod(LogLevel.Info, "User {userId}", CaptureParameters = false)]
                public static partial void NotCaptured(Logger logger, int userId);

                [LogMethodMarkup(LogLevel.Info, "[red]{Text}[/]")]
                public static partial void Markup(Logger logger, string text, long size);

                [LogMethod(LogLevel.Info, "{class} {builder} {day:yyyy}")]
                public static partial void Names(Logger logger, int @class, string? builder, DateOnly day);
            }

            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger)
                {
                    using var extra = new LogProperties { ("host", "a") };
                    GeneratedLogs.Disk(logger, new InvalidOperationException("boom"), "/var", 97.26, true, null, extra);
                    GeneratedLogs.NotCaptured(logger, 1);
                    GeneratedLogs.Markup(logger, "[x]", 12);
                    GeneratedLogs.Names(logger, 3, null, new DateOnly(2026, 12, 22));
                }
            }
            """);

        Assert.AreEqual(4, messages.Count);
        Assert.AreEqual("Disk /var at   97.3% (97.26) {raw} True", messages[0].Text);
        Assert.AreEqual("Disk {Path} at {usage,6:F1}% ({usage}) {{raw}} {isFull}", messages[0].Template);
        Assert.AreEqual("Path=/var:Text usage=97.26:FloatingPoint isFull=True:Boolean retries=null:Null host=a:Text", messages[0].Properties);
        Assert.IsInstanceOfType<InvalidOperationException>(messages[0].Exception);

        Assert.AreEqual("User 1", messages[1].Text);
        Assert.AreEqual("", messages[1].Properties);

        Assert.AreEqual("[red][[x]][/]", messages[2].Text);
        Assert.IsTrue(messages[2].IsMarkup);
        Assert.AreEqual("Text=[x]:Text size=12:Integer", messages[2].Properties);

        Assert.AreEqual("3  2026", messages[3].Text);
        Assert.AreEqual("class=3:Integer builder=null:Null day=2026-12-22:Date", messages[3].Properties);
    }

    private static List<RuntimeCaptureMessage> InvokeGenerated(string source)
    {
        _ = RunGenerator(CreateCompilation(source), out var outputCompilation, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        var invoke = EmitAssembly(outputCompilation).GetType("Demo.RuntimeInvoker")!.GetMethod("Invoke")!;

        var writer = new RuntimeCaptureWriter();
        LogManager.Initialize(new LogManagerConfig { RootLogger = { MinimumLevel = LogLevel.Trace, Writers = { writer } } });
        invoke.Invoke(null, [LogManager.GetLogger("Tests.Generated")]);
        LogManager.Shutdown();
        return writer.Messages;
    }

    [TestMethod]
    public void Generator_DoesNotCollideWithParameterNames()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;
            namespace Demo;
            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "{__builder}")]
                public static partial void Plain(Logger logger, int __builder);
                [LogMethodMarkup(LogLevel.Info, "{__properties}")]
                public static partial void Markup(Logger logger, int __properties);
                [LogMethod(LogLevel.Info, "message")]
                public static partial void LoggerName(Logger __builder);
                [LogMethodMarkup(LogLevel.Info, "message")]
                public static partial void PropertiesName(Logger logger, LogProperties __properties);
            }
            """);
        _ = RunGenerator(compilation, out var output, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(output);
    }

    [TestMethod]
    public void Generator_HandlesOverloadsAndKeywordContainers()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;
            namespace @namespace;
            public partial record @class
            {
                public static partial class Nested
                {
                    [LogMethod(LogLevel.Info, "{event}")]
                    public static partial void @void(Logger @this, int @event);
                    [LogMethod(LogLevel.Info, "{event}")]
                    public static partial void @void(Logger @this, long @event);
                }
            }
            """);
        _ = RunGenerator(compilation, out var output, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(output);
    }

    [TestMethod]
    public void Generator_HandlesNamesDifferingOnlyInCase()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;
            public static partial class Logs
            {
                [LogMethod(LogLevel.Info, "message")]
                public static partial void Method(Logger logger);
                [LogMethod(LogLevel.Info, "message")]
                public static partial void method(Logger logger);
            }
            """);
        _ = RunGenerator(compilation, out var output, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(output);
    }

    [TestMethod]
    public void Generator_RejectsAmbiguousCaseInsensitivePlaceholder()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;
            public static partial class Logs
            {
                [LogMethod(LogLevel.Info, "{Id}")]
                public static partial void Method(Logger logger, int id, int ID);
            }
            """);
        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0003");
    }

    [TestMethod]
    public void Generator_RejectsGenericContainingTypes()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;
            public partial class Outer<T>
            {
                public static partial class Nested
                {
                    [LogMethod(LogLevel.Info, "message")]
                    public static partial void Method(Logger logger);
                }
            }
            """);
        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0001");
    }

    [TestMethod]
    public void GeneratedMethods_MatchExactParameterCaseFirst()
    {
        var messages = InvokeGenerated(
            """
            using XenoAtom.Logging;
            namespace Demo;
            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "{id} {ID}")]
                public static partial void Values(Logger logger, int id, int ID);
            }
            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger) => GeneratedLogs.Values(logger, 1, 2);
            }
            """);
        Assert.AreEqual("1 2", messages.Single().Text);
        Assert.AreEqual("id=1:Integer ID=2:Integer", messages[0].Properties);
    }

    [TestMethod]
    public void GeneratedMethods_PreserveFormatEscapesAndWhitespace()
    {
        var messages = InvokeGenerated(
            """"
            using XenoAtom.Logging;
            namespace Demo;
            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "{value:000 }")]
                public static partial void Plain(Logger logger, int value);
                [LogMethodMarkup(LogLevel.Info, "{value:000\" ms\"} {{ok}}")]
                public static partial void Markup(Logger logger, int value);
            }
            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger)
                {
                    GeneratedLogs.Plain(logger, 7);
                    GeneratedLogs.Markup(logger, 7);
                }
            }
            """");
        Assert.AreEqual("007 ", messages[0].Text);
        Assert.AreEqual("007 ms {ok}", messages[1].Text);
    }

    [TestMethod]
    public void GeneratedMethods_ContainFailingObjectFormatting()
    {
        var messages = InvokeGenerated(
            """
            using System;
            using XenoAtom.Logging;
            namespace Demo;
            public sealed class BadValue
            {
                public override string ToString() => throw new InvalidOperationException();
            }
            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "Value {value}")]
                public static partial void Plain(Logger logger, object value);
                [LogMethodMarkup(LogLevel.Info, "Value {value}")]
                public static partial void Markup(Logger logger, object value);
            }
            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger)
                {
                    GeneratedLogs.Plain(logger, new BadValue());
                    GeneratedLogs.Markup(logger, new BadValue());
                }
            }
            """);
        Assert.HasCount(2, messages);
        foreach (var message in messages)
        {
            Assert.AreEqual("Value <format error: InvalidOperationException>", message.Text);
            Assert.AreEqual("value=<format error: InvalidOperationException>:Text", message.Properties);
        }
    }

    [TestMethod]
    public void GeneratedMethods_CaptureNullableBooleans()
    {
        var messages = InvokeGenerated(
            """
            using XenoAtom.Logging;
            namespace Demo;
            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "{flag} {missing}")]
                public static partial void Values(Logger logger, bool? flag, bool? missing);
            }
            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger) => GeneratedLogs.Values(logger, true, null);
            }
            """);
        Assert.AreEqual("True ", messages.Single().Text);
        Assert.AreEqual("flag=True:Boolean missing=null:Null", messages[0].Properties);
    }

    [TestMethod]
    public void GeneratedMarkup_UsesInvariantCultureAndContainsFormatErrors()
    {
        var culture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("fr-FR");
            var messages = InvokeGenerated(
                """
                using XenoAtom.Logging;
                namespace Demo;
                public static partial class GeneratedLogs
                {
                    [LogMethodMarkup(LogLevel.Info, "{value:F1} {bad:Q}")]
                    public static partial void Values(Logger logger, double value, int bad);
                }
                public static class RuntimeInvoker
                {
                    public static void Invoke(Logger logger) => GeneratedLogs.Values(logger, 1.5, 1);
                }
                """);
            Assert.AreEqual("1.5 <format error: FormatException>", messages.Single().Text);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = culture;
        }
    }

    [TestMethod]
    public void GeneratedMethods_AcceptCharacterSpans()
    {
        var compilation = CreateCompilation(
            """
            using System;
            using XenoAtom.Logging;
            namespace Demo;
            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "{value}")]
                public static partial void Values(Logger logger, ReadOnlySpan<char> value);
            }
            """);
        _ = RunGenerator(compilation, out var output, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(output);
    }

    [TestMethod]
    public void GeneratedMethods_UseSpanFormattingForReferenceTypes()
    {
        var messages = InvokeGenerated(
            """
            using System;
            using XenoAtom.Logging;
            namespace Demo;
            public sealed class Value<T> : ISpanFormattable
            {
                public override string ToString() => throw new InvalidOperationException("Must use TryFormat");
                public string ToString(string? format, IFormatProvider? provider) => ToString();
                public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
                {
                    charsWritten = 0;
                    var text = format.IsEmpty ? "1.5".AsSpan() : format;
                    if (!text.TryCopyTo(destination)) return false;
                    charsWritten = text.Length;
                    return true;
                }
            }
            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "{value:custom}")]
                public static partial void Method(Logger logger, Value<bool>? value);
                [LogMethod(LogLevel.Info, "{value}")]
                public static partial void Interface(Logger logger, ISpanFormattable? value);
            }
            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger)
                {
                    GeneratedLogs.Method(logger, new Value<bool>());
                    GeneratedLogs.Method(logger, null);
                    GeneratedLogs.Interface(logger, new Value<bool>());
                }
            }
            """);
        Assert.AreEqual("custom", messages[0].Text);
        Assert.AreEqual("value=1.5:Text", messages[0].Properties);
        Assert.AreEqual("", messages[1].Text);
        Assert.AreEqual("value=null:Null", messages[1].Properties);
        Assert.AreEqual("1.5", messages[2].Text);
    }

    [TestMethod]
    [DataRow("Trace")]
    [DataRow("Debug")]
    [DataRow("Info")]
    [DataRow("Warn")]
    [DataRow("Error")]
    [DataRow("Fatal")]
    [DataRow("Log")]
    [DataRow("TraceMarkup")]
    [DataRow("DebugMarkup")]
    [DataRow("InfoMarkup")]
    [DataRow("WarnMarkup")]
    [DataRow("ErrorMarkup")]
    [DataRow("FatalMarkup")]
    [DataRow("LogMarkup")]
    public void LogOverloads_KeepPropertiesAndAttachmentsSeparate(string method)
    {
        var calls = new StringBuilder();
        for (var mask = 0; mask < 8; mask++)
        {
            var arguments = new List<string>();
            if (method is "Log" or "LogMarkup") arguments.Add("LogLevel.Info");
            if ((mask & 4) != 0) arguments.Add("eventId");
            if ((mask & 2) != 0) arguments.Add("attachment");
            if ((mask & 1) != 0) arguments.Add("properties");
            var prefix = arguments.Count == 0 ? "" : string.Join(", ", arguments) + ", ";
            calls.AppendLine($"logger.{method}({prefix}\"hello 42\");");
            calls.AppendLine($"logger.{method}({prefix}$\"hello {{42}}\");");
        }

        var messages = InvokeGenerated(
            $$"""
            using System;
            using XenoAtom.Logging;
            namespace Demo;
            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger)
                {
                    var eventId = new LogEventId(1, "Event");
                    object attachment = new InvalidOperationException("attached");
                    using var properties = new LogProperties { ("id", 7) };
                    {{calls}}
                }
            }
            """);
        Assert.HasCount(16, messages);
        for (var i = 0; i < messages.Count; i++)
        {
            Assert.AreEqual("hello 42", messages[i].Text);
            Assert.AreEqual((i / 2 & 1) != 0 ? "id=7:Integer" : "", messages[i].Properties, $"{method}: {i}");
            Assert.AreEqual((i / 2 & 2) != 0, messages[i].Exception is InvalidOperationException, $"{method}: {i}");
            Assert.AreEqual((i / 2 & 4) != 0 ? new LogEventId(1, "Event") : default, messages[i].EventId, $"{method}: {i}");
            Assert.AreEqual(method.EndsWith("Markup", StringComparison.Ordinal), messages[i].IsMarkup, $"{method}: {i}");
        }
    }

    [TestMethod]
    [DataRow("Info")]
    [DataRow("InfoMarkup")]
    public void LogOverloads_KeepStringAndNullAttachments(string method)
    {
        var messages = InvokeGenerated(
            $$"""
            using XenoAtom.Logging;
            namespace Demo;
            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger)
                {
                    using var properties = new LogProperties { ("id", 7) };
                    var eventId = new LogEventId(1, "Event");
                    logger.{{method}}("attached", "message");
                    logger.{{method}}("attached", $"{"message"}");
                    logger.{{method}}(eventId, "attached", properties, $"{"message"}");
                    logger.{{method}}(null, "message");
                    logger.{{method}}(null, $"{"message"}");
                    logger.{{method}}(eventId, null, properties, $"{"message"}");
                    logger.{{method}}($"{null} {(bool?)null} {(int?)null} {(System.DayOfWeek?)null} {(char?)null}");
                }
            }
            """);
        Assert.HasCount(7, messages);
        for (var i = 0; i < 6; i++)
        {
            Assert.AreEqual("message", messages[i].Text);
            Assert.AreEqual(i < 3 ? "attached" : null, messages[i].Attachment);
            Assert.AreEqual(i % 3 == 2 ? "id=7:Integer" : "", messages[i].Properties);
        }
        Assert.AreEqual("    ", messages[6].Text);
    }

    [TestMethod]
    public void GeneratedMethods_DoNotAllocateAfterWarmup()
    {
        var compilation = CreateCompilation(
            """
            using System;
            using System.Net;
            using XenoAtom.Logging;
            namespace Demo;
            public static partial class GeneratedLogs
            {
                [LogMethod(LogLevel.Info, "{id} {flag} {day} {address}")]
                public static partial void Plain(Logger logger, int id, bool? flag, DayOfWeek day, IPAddress address);
                [LogMethodMarkup(LogLevel.Info, "[red]{id} {text}[/]")]
                public static partial void Markup(Logger logger, int id, string text);
            }
            public static class RuntimeInvoker
            {
                public static void Invoke(Logger logger)
                {
                    GeneratedLogs.Plain(logger, 42, true, DayOfWeek.Friday, IPAddress.Loopback);
                    GeneratedLogs.Markup(logger, 42, "[value]");
                }
            }
            """);
        _ = RunGenerator(compilation, out var output, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        var invoke = EmitAssembly(output).GetType("Demo.RuntimeInvoker")!.GetMethod("Invoke")!.CreateDelegate<Action<Logger>>();
        LogManager.Initialize(new LogManagerConfig
        {
            CaptureInterpolatedValues = true,
            RootLogger = { MinimumLevel = LogLevel.Trace, Writers = { new NullWriter() } }
        });
        var logger = LogManager.GetLogger("Tests.Generated.Allocations");
        for (var i = 0; i < 100; i++) invoke(logger);
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1000; i++) invoke(logger);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.IsLessThan(1000, allocated, $"{allocated} bytes");
    }

    [TestMethod]
    public void Generator_DiagnosesUnsupportedRefLikeParameters()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;
            public ref struct Value { }
            public static partial class Logs
            {
                [LogMethod(LogLevel.Info, "{value}")]
                public static partial void Method(Logger logger, Value value);
            }
            """);
        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0001");
    }

    [TestMethod]
    public void Generator_PreservesExtensionAndScopedParameters()
    {
        var compilation = CreateCompilation(
            """
            using System;
            using XenoAtom.Logging;
            public static partial class Logs
            {
                [LogMethod(LogLevel.Info, "{value}")]
                public static partial void Method(this Logger logger, scoped ReadOnlySpan<char> value);
            }
            """);
        _ = RunGenerator(compilation, out var output, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(output);
    }

    [TestMethod]
    public void Generator_HandlesImplicitPrivateMethods()
    {
        var compilation = CreateCompilation(
            """
            using XenoAtom.Logging;
            public static partial class Logs
            {
                [LogMethod(LogLevel.Info, "{value}")]
                static partial void Method(Logger logger, int value);
            }
            """);
        _ = RunGenerator(compilation, out var output, out var diagnostics);
        AssertNoErrors(diagnostics, "Generator diagnostics");
        AssertCompilationSuccess(output);
    }

    [TestMethod]
    public void InterpolatedLogging_AcceptsNullLiteralAndNullableBoolean()
    {
        AssertCompilationSuccess(CreateCompilation(
            """
            using XenoAtom.Logging;
            public static class Calls
            {
                public static void Log(Logger logger, bool? flag)
                {
                    logger.Info($"{null} {flag}");
                    logger.Info(null, "plain");
                    logger.Info(null, $"value {1}");
                }
            }
            """));
    }

    [TestMethod]
    public void Builder_CanBeDisposedWithoutLogging()
    {
        AssertCompilationSuccess(CreateCompilation(
            """
            using XenoAtom.Logging;
            public static class Calls
            {
                public static void Log(Logger logger)
                {
                    using var builder = new LogMessageBuilder(logger, LogLevel.Info);
                    builder.AppendLiteral("abandoned");
                }
            }
            """));
    }

    [TestMethod]
    [DataRow("Info")]
    [DataRow("InfoMarkup")]
    public void InterpolatedLogging_AcceptsScopedSpans(string method)
    {
        AssertCompilationSuccess(CreateCompilation(
            $$"""
            using System;
            using XenoAtom.Logging;
            public static class Calls
            {
                public static void Log(Logger logger, scoped ReadOnlySpan<char> chars, scoped ReadOnlySpan<byte> bytes)
                {
                    Span<char> localChars = stackalloc char[] { '[', 'x', ']' };
                    Span<byte> localBytes = stackalloc byte[] { 91, 120, 93 };
                    logger.{{method}}($"{chars} {bytes} {localChars} {localBytes}");
                    using var builder = new LogMessageBuilder(logger, LogLevel.Info);
                    builder.AppendLiteral(chars);
                    builder.AppendLiteral(bytes);
                    builder.AppendFormatted(chars);
                    builder.AppendFormatted(bytes);
                    builder.AppendProperty("chars", chars);
                }
            }
            """));
    }

    [TestMethod]
    [DataRow("public static partial void Log<T>(Logger logger, T value);")]
    [DataRow("public static partial void Log(Logger logger, ref int value);")]
    [DataRow("public static partial void Log(Logger logger, in int value);")]
    [DataRow("public static partial void Log(Logger logger, out int value);")]
    public void Generator_RejectsUnsupportedSignatures(string signature)
    {
        var compilation = CreateCompilation(
            $$"""
            using XenoAtom.Logging;
            public static partial class Logs
            {
                [LogMethod(LogLevel.Info, "{value}")]
                {{signature}}
            }
            """);
        _ = RunGenerator(compilation, out _, out var diagnostics);
        AssertHasDiagnostic(diagnostics, "XLG0001");
    }

    private static GeneratorDriver RunGenerator(
        CSharpCompilation compilation,
        out CSharpCompilation outputCompilation,
        out ImmutableArray<Diagnostic> diagnostics)
    {
        var parseOptions = (CSharpParseOptions)compilation.SyntaxTrees[0].Options;
        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: [new LogMethodGenerator().AsSourceGenerator()],
            parseOptions: parseOptions);
        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var updatedCompilation, out diagnostics);
        outputCompilation = (CSharpCompilation)updatedCompilation;
        return driver;
    }

    private static string GetGeneratedSource(GeneratorDriver driver)
    {
        var runResult = driver.GetRunResult();
        Assert.AreEqual(1, runResult.Results.Length);
        Assert.AreEqual(1, runResult.Results[0].GeneratedSources.Length);
        return runResult.Results[0].GeneratedSources[0].SourceText.ToString();
    }

    private static CSharpCompilation CreateCompilation(string source, bool includeTerminalReference = true)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(
            source,
            CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview));

        return CSharpCompilation.Create(
            assemblyName: "XenoAtom.Logging.GeneratorTests.Compilation",
            syntaxTrees: [syntaxTree],
            references: GetMetadataReferences(includeTerminalReference),
            options: new CSharpCompilationOptions(
                outputKind: OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));
    }

    private static IReadOnlyList<MetadataReference> GetMetadataReferences(bool includeTerminalReference)
    {
        var references = new List<MetadataReference>();
        var trustedAssemblies = (string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES");
        if (!string.IsNullOrEmpty(trustedAssemblies))
        {
            foreach (var assemblyPath in trustedAssemblies.Split(Path.PathSeparator))
            {
                if (!includeTerminalReference &&
                    string.Equals(Path.GetFileName(assemblyPath), "XenoAtom.Logging.Terminal.dll", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                references.Add(MetadataReference.CreateFromFile(assemblyPath));
            }
        }

        references.Add(MetadataReference.CreateFromFile(typeof(Logger).Assembly.Location));
        if (includeTerminalReference)
        {
            references.Add(MetadataReference.CreateFromFile(typeof(LoggerMarkupExtensions).Assembly.Location));
        }

        return references;
    }

    private static void AssertNoErrors(IEnumerable<Diagnostic> diagnostics, string name)
    {
        var errors = diagnostics.Where(static x => x.Severity == DiagnosticSeverity.Error).ToArray();
        Assert.AreEqual(0, errors.Length, $"{name}{Environment.NewLine}{string.Join(Environment.NewLine, errors.Select(static x => x.ToString()))}");
    }

    private static void AssertCompilationSuccess(Compilation compilation)
    {
        using var stream = new MemoryStream();
        var emitResult = compilation.Emit(stream);
        if (!emitResult.Success)
        {
            var text = string.Join(Environment.NewLine, emitResult.Diagnostics.Select(static x => x.ToString()));
            Assert.Fail(text);
        }
    }

    private static Assembly EmitAssembly(Compilation compilation)
    {
        using var stream = new MemoryStream();
        var emitResult = compilation.Emit(stream);
        if (!emitResult.Success)
        {
            var text = string.Join(Environment.NewLine, emitResult.Diagnostics.Select(static x => x.ToString()));
            Assert.Fail(text);
        }

        return Assembly.Load(stream.ToArray());
    }

    private static void AssertHasDiagnostic(IEnumerable<Diagnostic> diagnostics, string id)
    {
        if (!diagnostics.Any(diagnostic => diagnostic.Id == id))
        {
            var text = string.Join(Environment.NewLine, diagnostics.Select(static x => x.ToString()));
            Assert.Fail($"Expected diagnostic {id}.{Environment.NewLine}{text}");
        }
    }

    private sealed class RuntimeCaptureWriter : LogWriter
    {
        public List<RuntimeCaptureMessage> Messages { get; } = [];

        protected override void Log(LogMessage logMessage)
        {
            var properties = new List<string>();
            foreach (var property in logMessage.Properties)
            {
                properties.Add($"{property.Name}={property.Value}:{property.Kind}");
            }

            Messages.Add(new RuntimeCaptureMessage(
                logMessage.Text.ToString(),
                logMessage.IsMarkup,
                logMessage.MessageTemplate,
                logMessage.Exception,
                string.Join(' ', properties),
                logMessage.EventId,
                logMessage.Attachment));
        }
    }

    private sealed class NullWriter : LogWriter
    {
        protected override void Log(LogMessage logMessage)
        {
        }
    }

    private readonly record struct RuntimeCaptureMessage(string Text, bool IsMarkup, string? Template, Exception? Exception, string Properties, LogEventId EventId, object? Attachment);
}
