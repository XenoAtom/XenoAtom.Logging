// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Buffers;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;
using XenoAtom.Logging.Formatters;
using XenoAtom.Logging.Writers;

namespace XenoAtom.Logging.Tests;

[TestClass]
public class FileLogWriterTests
{
    private string _tempDirectory = null!;

    [TestInitialize]
    public void Initialize()
    {
        LogManager.Shutdown();
        _tempDirectory = Path.Combine(Path.GetTempPath(), "XenoAtom.Logging.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDirectory);
    }

    [TestCleanup]
    public void Cleanup()
    {
        LogManager.Shutdown();
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }

    [TestMethod]
    public void FileLogWriter_WritesFormattedEntries()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var writer = new FileLogWriter(new FileLogWriterOptions(filePath) { AutoFlush = true });
        var config = CreateConfig(writer);

        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.Basic");
        logger.Info("hello file");
        LogManager.Shutdown();

        var lines = File.ReadAllLines(filePath);
        Assert.AreEqual(1, lines.Length);
        Assert.IsTrue(lines[0].Contains("hello file", StringComparison.Ordinal));
        Assert.IsTrue(lines[0].Contains("Tests.File.Basic", StringComparison.Ordinal));
    }

    [TestMethod]
    public void FileLogWriter_DefaultsToRollOnStartupWithCreationTimestamp()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var creationTime = new DateTime(2026, 05, 17, 14, 03, 27, 456, DateTimeKind.Utc);
        var expectedArchiveFileName = "app.2026-05-17-14_03_27_456.log";

        File.WriteAllText(filePath, "previous run");
        File.SetCreationTimeUtc(filePath, creationTime);

        var writer = new FileLogWriter(new FileLogWriterOptions(filePath) { AutoFlush = true });
        LogManager.Initialize(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.File.Roll.Startup");
        logger.Info("current run");
        LogManager.Shutdown();

        var archivePath = Path.Combine(_tempDirectory, expectedArchiveFileName);
        Assert.IsTrue(
            File.Exists(archivePath),
            "The previous active log should be archived using its creation timestamp.");

        var activeText = File.ReadAllText(filePath);
        var archiveText = File.ReadAllText(archivePath);
        Assert.IsTrue(activeText.Contains("current run", StringComparison.Ordinal));
        Assert.IsFalse(activeText.Contains("previous run", StringComparison.Ordinal));
        Assert.AreEqual("previous run", archiveText);
    }

    [TestMethod]
    public void FileLogWriter_RollOnStartup_CanBeDisabled()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        File.WriteAllText(filePath, "previous run" + Environment.NewLine);

        var writer = new FileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true,
                RollOnStartup = false
            });

        LogManager.Initialize(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.File.Roll.Startup.Disabled");
        logger.Info("current run");
        LogManager.Shutdown();

        var activeText = File.ReadAllText(filePath);
        Assert.AreEqual(0, Directory.GetFiles(_tempDirectory, "app.*.log", SearchOption.TopDirectoryOnly).Length);
        Assert.IsTrue(activeText.Contains("previous run", StringComparison.Ordinal));
        Assert.IsTrue(activeText.Contains("current run", StringComparison.Ordinal));
    }

    [TestMethod]
    public void FileLogWriter_DefaultRetentionCleansUpStartupArchives()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var firstArchiveTimestamp = new DateTime(2026, 01, 01, 0, 0, 0, DateTimeKind.Utc);

        for (var index = 0; index < FileLogWriterOptions.DefaultRetainedFileCountLimit + 3; index++)
        {
            var timestamp = firstArchiveTimestamp.AddMinutes(index);
            var archivePath = Path.Combine(
                _tempDirectory,
                $"app.{timestamp.ToString("yyyy-MM-dd-HH_mm_ss_fff", CultureInfo.InvariantCulture)}.log");
            File.WriteAllText(archivePath, "archive");
        }

        var activeCreationTime = firstArchiveTimestamp.AddDays(1);
        var expectedStartupArchiveName =
            $"app.{activeCreationTime.ToString("yyyy-MM-dd-HH_mm_ss_fff", CultureInfo.InvariantCulture)}.log";
        File.WriteAllText(filePath, "previous run");
        File.SetCreationTimeUtc(filePath, activeCreationTime);

        var writer = new FileLogWriter(new FileLogWriterOptions(filePath));
        writer.Dispose();

        var archives = Directory.GetFiles(_tempDirectory, "app.*.log", SearchOption.TopDirectoryOnly)
            .Select(Path.GetFileName)
            .ToArray();

        Assert.AreEqual(FileLogWriterOptions.DefaultRetainedFileCountLimit, archives.Length);
        CollectionAssert.Contains(archives, expectedStartupArchiveName);
        CollectionAssert.DoesNotContain(archives, "app.2026-01-01-00_00_00_000.log");
    }

    [TestMethod]
    public void FileLogWriter_StripsMarkupPayloads()
    {
        var filePath = Path.Combine(_tempDirectory, "markup.log");
        var writer = new FileLogWriter(new FileLogWriterOptions(filePath) { AutoFlush = true });
        var config = CreateConfig(writer);

        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.Markup");
        logger.InfoMarkup("[green]ready[/] [bold]ok[/]");
        LogManager.Shutdown();

        var lines = File.ReadAllLines(filePath);
        Assert.AreEqual(1, lines.Length);
        Assert.IsTrue(lines[0].Contains("ready ok", StringComparison.Ordinal));
        Assert.IsFalse(lines[0].Contains("[green]", StringComparison.Ordinal));
        Assert.IsFalse(lines[0].Contains("[bold]", StringComparison.Ordinal));
    }

    [TestMethod]
    public void FileLogWriter_RollsBySize_AndAppliesRetention()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var writer = new FileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true,
                FileSizeLimitBytes = 96,
                RetainedFileCountLimit = 2
            });

        LogManager.Initialize(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.File.Roll.Size");

        for (var index = 0; index < 30; index++)
        {
            logger.Info($"entry-{index}-abcdefghijklmnopqrstuvwxyz");
        }

        LogManager.Shutdown();

        var archivedFiles = Directory.GetFiles(_tempDirectory, "app.*.log", SearchOption.TopDirectoryOnly);
        var allFiles = Directory.GetFiles(_tempDirectory, "app*.log", SearchOption.TopDirectoryOnly);

        Assert.IsTrue(allFiles.Length >= 2, "Expected active + archived files.");
        Assert.IsTrue(archivedFiles.Length <= 2, "Retention limit was not applied.");
        Assert.IsTrue(File.Exists(filePath), "Active file is missing.");
    }

    [TestMethod]
    public void FileLogWriter_RollsByInterval()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var timeProvider = new MutableTimeProvider(new DateTimeOffset(2026, 01, 01, 10, 0, 0, TimeSpan.Zero));
        var writer = new FileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true,
                RollingInterval = FileRollingInterval.Daily
            });

        var config = CreateConfig(writer);
        config.TimeProvider = timeProvider;

        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.Roll.Interval");

        logger.Info("day-one");
        timeProvider.SetUtcNow(new DateTimeOffset(2026, 01, 02, 10, 0, 0, TimeSpan.Zero));
        logger.Info("day-two");
        LogManager.Shutdown();

        var archivedFiles = Directory.GetFiles(_tempDirectory, "app.*.log", SearchOption.TopDirectoryOnly);
        Assert.AreEqual(1, archivedFiles.Length);

        var archivedText = File.ReadAllText(archivedFiles[0]);
        var activeText = File.ReadAllText(filePath);

        Assert.IsTrue(archivedText.Contains("day-one", StringComparison.Ordinal));
        Assert.IsFalse(archivedText.Contains("day-two", StringComparison.Ordinal));
        Assert.IsTrue(activeText.Contains("day-two", StringComparison.Ordinal));
    }

    [TestMethod]
    public void JsonFileLogWriter_WritesValidJsonLines()
    {
        var filePath = Path.Combine(_tempDirectory, "app.jsonl");
        var writer = new JsonFileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true
            });
        var config = CreateConfig(writer);
        LogManager.Initialize(config);

        var logger = LogManager.GetLogger("Tests.File.Json");
        var properties = new LogProperties { ("UserId", 42), ("Name", "Ada") };
        logger.Info(new LogEventId(7, "UserEvent"), properties, "structured message");
        LogManager.Shutdown();

        var lines = File.ReadAllLines(filePath);
        Assert.AreEqual(1, lines.Length);

        using var document = JsonDocument.Parse(lines[0]);
        var root = document.RootElement;
        Assert.AreEqual("Tests.File.Json", root.GetProperty("logger").GetString());
        Assert.AreEqual("Information", root.GetProperty("level").GetString());
        Assert.AreEqual("structured message", root.GetProperty("message").GetString());
        Assert.AreEqual(7, root.GetProperty("eventId").GetProperty("id").GetInt32());
        Assert.AreEqual("UserEvent", root.GetProperty("eventId").GetProperty("name").GetString());
        Assert.AreEqual(2, root.GetProperty("properties").GetArrayLength());
    }

    [TestMethod]
    public void JsonFileLogWriter_CanUseFormatterOptions()
    {
        var filePath = Path.Combine(_tempDirectory, "app.jsonl");
        var writer = new JsonFileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true
            },
            new JsonLogFormatterOptions
            {
                FieldNamingPolicy = JsonLogFieldNamingPolicy.SnakeCase,
                IncludeScopes = false
            });

        LogManager.Initialize(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.File.Json.Options");
        logger.Info(new LogEventId(12, "SnakeEvent"), new LogProperties { ("UserId", 42) }, "snake-message");
        LogManager.Shutdown();

        var lines = File.ReadAllLines(filePath);
        Assert.AreEqual(1, lines.Length);

        using var document = JsonDocument.Parse(lines[0]);
        var root = document.RootElement;

        Assert.AreEqual("Tests.File.Json.Options", root.GetProperty("logger").GetString());
        Assert.IsTrue(root.TryGetProperty("event_id", out _));
        Assert.IsFalse(root.TryGetProperty("eventId", out _));
        Assert.IsFalse(root.TryGetProperty("scopes", out _));
    }

    [TestMethod]
    public void JsonFileLogWriter_DefaultsToLfNewline()
    {
        var filePath = Path.Combine(_tempDirectory, "app.jsonl");
        var writer = new JsonFileLogWriter(filePath);
        LogManager.Initialize(CreateConfig(writer));

        var logger = LogManager.GetLogger("Tests.File.Json.NewLine");
        logger.Info("line-one");
        logger.Info("line-two");
        LogManager.Shutdown();

        var content = File.ReadAllText(filePath);
        Assert.IsTrue(content.Contains('\n'));
        Assert.IsFalse(content.Contains("\r\n", StringComparison.Ordinal), "JsonFileLogWriter should default to LF newlines.");
    }

    [TestMethod]
    public void FileLogWriter_IgnoreFailureMode_DropsFailedWriteAndInvokesHandler()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var failures = new List<FileLogWriterFailureContext>();
        var writer = new SyntheticFailureFileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                // Avoid relying on platform-specific file locking/rename semantics.
                // We inject a deterministic IOException during rolling to validate FailureMode.Ignore behavior.
                AutoFlush = false,
                FileSizeLimitBytes = 1,
                FailureMode = FileLogWriterFailureMode.Ignore,
                FailureHandler = context => failures.Add(context)
            });

        LogManager.Initialize(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.File.Failure.Ignore");

        logger.Info("first");
        writer.FailNextFlush();
        logger.Info("second");

        logger.Info("third");
        LogManager.Shutdown();

        Assert.IsTrue(failures.Count > 0);
        Assert.IsTrue(failures.Any(static failure => !failure.WillRetry));

        var logFiles = Directory.GetFiles(_tempDirectory, "app*.log", SearchOption.TopDirectoryOnly);
        var contents = string.Concat(logFiles.Select(File.ReadAllText));
        Assert.IsTrue(contents.Contains("first", StringComparison.Ordinal));
        Assert.IsTrue(contents.Contains("third", StringComparison.Ordinal));
    }

    [TestMethod]
    [DataRow(FileLogWriterFailureMode.Throw, 1)]
    [DataRow(FileLogWriterFailureMode.Retry, 1)]
    [DataRow(FileLogWriterFailureMode.Ignore, 0)]
    public void FileLogWriter_FailedRoll_DoesNotLoseMessages(FileLogWriterFailureMode failureMode, int expectedErrorCount)
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var failures = new List<FileLogWriterFailureContext>();
        var writer = new SyntheticFailureFileLogWriter(
            new FileLogWriterOptions(filePath) { FileSizeLimitBytes = 1, FailureMode = failureMode, FailureHandler = failures.Add });
        LogManager.Initialize(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.File.FailedRoll");

        logger.Info("first");
        writer.FailNextFlush();
        logger.Info("second");
        logger.Info("third");
        LogManager.Shutdown();

        Assert.HasCount(1, failures);
        Assert.AreEqual(expectedErrorCount, writer.ErrorCount);
        // The roll is not attempted again right away
        var lines = File.ReadAllLines(filePath);
        Assert.HasCount(3, lines);
        Assert.EndsWith("third", lines[2]);
    }

    [TestMethod]
    public void FileLogWriter_RetriedFlush_DoesNotDuplicateMessage()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var writer = new SyntheticFailureFileLogWriter(
            new FileLogWriterOptions(filePath) { AutoFlush = true, FailureMode = FileLogWriterFailureMode.Retry, RetryDelay = TimeSpan.Zero });
        LogManager.Initialize(CreateConfig(writer));

        writer.FailNextFlush();
        LogManager.GetLogger("Tests.File.Retry").Info("once");
        LogManager.Shutdown();

        Assert.HasCount(1, File.ReadAllLines(filePath));
        Assert.AreEqual(0, writer.ErrorCount);
    }

    [TestMethod]
    public void FileLogWriter_FailedFlush_StillClosesFile()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var writer = new SyntheticFailureFileLogWriter(new FileLogWriterOptions(filePath) { FileShare = FileShare.None });
        writer.FailNextFlush();
        Assert.ThrowsExactly<IOException>(writer.Dispose);

        using var stream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    }

    [TestMethod]
    public void FileLogWriter_Retention_KeepsFilesOfOtherLogs()
    {
        string[] otherLogs = ["app.web.log", "app.web.2026-01-01-00_00_00_000.log", "application.log"];
        foreach (var name in otherLogs)
        {
            File.WriteAllText(Path.Combine(_tempDirectory, name), name);
        }

        var writer = new FileLogWriter(new FileLogWriterOptions(Path.Combine(_tempDirectory, "app.log")) { FileSizeLimitBytes = 1, RetainedFileCountLimit = 0 });
        LogManager.Initialize(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.File.Retention.Others");
        logger.Info("first");
        logger.Info("second");
        LogManager.Shutdown();

        CollectionAssert.AreEquivalent(
            (string[])["app.log", .. otherLogs],
            Directory.GetFiles(_tempDirectory).Select(Path.GetFileName).ToArray());
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void FileLogWriter_DefaultRetention_OnlyDeletesValidArchiveNames(bool explicitFormatter)
    {
        string[] otherLogs =
        [
            "app.2.log", "app.2026-worker.log", "app.2026-99-99-00_00_00_000.log",
            "app.2026-01-01-00_00_00_000.web.log"
        ];
        foreach (var name in otherLogs)
        {
            File.WriteAllText(Path.Combine(_tempDirectory, name), name);
        }

        var options = new FileLogWriterOptions(Path.Combine(_tempDirectory, "app.log"))
        {
            FileSizeLimitBytes = 1,
            RetainedFileCountLimit = 0,
            ArchiveFileNameFormatter = explicitFormatter ? FileArchiveFileNameFormatters.Default : null
        };
        LogManager.Initialize(CreateConfig(new FileLogWriter(options)));
        var logger = LogManager.GetLogger("Tests.File.Retention.ValidNames");
        logger.Info("first");
        logger.Info("second");
        LogManager.Shutdown();

        CollectionAssert.AreEquivalent(
            (string[])["app.log", .. otherLogs],
            Directory.GetFiles(_tempDirectory).Select(Path.GetFileName).ToArray());
    }

    [TestMethod]
    public void FileLogWriter_Retention_WithSameTimestamp_KeepsNewestSequences()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var config = CreateConfig(new FileLogWriter(new FileLogWriterOptions(filePath)
        {
            FileSizeLimitBytes = 1, RetainedFileCountLimit = 2, AutoFlush = true
        }));
        config.TimeProvider = new MutableTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.Retention.Sequences");
        for (var i = 0; i < 16; i++)
        {
            logger.Info($"entry-{i:D2}");
        }

        LogManager.Shutdown();
        var retained = Directory.GetFiles(_tempDirectory).SelectMany(File.ReadAllLines).ToArray();
        Assert.HasCount(3, retained);
        foreach (var i in new[] { 13, 14, 15 })
        {
            Assert.IsTrue(retained.Any(line => line.EndsWith($"entry-{i:D2}", StringComparison.Ordinal)));
        }
    }

    [TestMethod]
    public void FileLogWriter_PartialWrite_RetryDoesNotDuplicatePrefix()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        using var writer = new FileLogWriter(new FileLogWriterOptions(filePath)
        {
            AutoFlush = true, FailureMode = FileLogWriterFailureMode.Retry, RetryDelay = TimeSpan.Zero
        });
        var streamField = typeof(FileLogWriter).GetField("_stream", BindingFlags.Instance | BindingFlags.NonPublic)!;
        ((FileStream)streamField.GetValue(writer)!).Dispose();
        using var stream = new PartialWriteFileStream(filePath);
        streamField.SetValue(writer, stream);
        LogManager.Initialize(CreateConfig(writer));
        LogManager.GetLogger("Tests.File.PartialWrite").Info("whole-message");
        LogManager.Shutdown();

        var content = File.ReadAllText(filePath);
        Assert.AreEqual(1, content.Split("Tests.File.PartialWrite").Length - 1);
        Assert.HasCount(1, File.ReadAllLines(filePath));
        Assert.AreEqual(0, writer.ErrorCount);
    }

    [TestMethod]
    public void FileLogWriter_FailedReopen_ReportsIoError_AndRecoversDirectory()
    {
        var directory = Path.Combine(_tempDirectory, "logs");
        var filePath = Path.Combine(directory, "app.log");
        var errors = new List<LogError>();
        var writer = new ReopenFailureFileLogWriter(new FileLogWriterOptions(filePath) { FileSizeLimitBytes = 1 });
        var config = CreateConfig(writer);
        config.ErrorHandler = errors.Add;
        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.Reopen");
        logger.Info("first");
        writer.FailNextReopen = true;
        logger.Info("second");
        File.Delete(directory);
        logger.Info("recovered");
        LogManager.Shutdown();

        Assert.HasCount(1, errors);
        Assert.IsInstanceOfType<IOException>(errors[0].Exception);
        Assert.EndsWith("recovered", File.ReadAllLines(filePath).Single());
    }

    [TestMethod]
    public void FileLogWriter_RejectsInvalidInterval_BeforeOpeningFile()
    {
        var filePath = Path.Combine(_tempDirectory, "invalid.log");
        try
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new FileLogWriter(
                new FileLogWriterOptions(filePath) { RollingInterval = (FileRollingInterval)99 }));
            using var stream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }
        finally
        {
            // Releases the leaked stream when this regression is run against the unfixed constructor.
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }

    [TestMethod]
    [OSCondition(OperatingSystems.Windows)] // Other systems only lock a file opened with FileShare.None
    public void FileLogWriter_DefaultSharing_RejectsASecondWriter()
    {
        var filePath = Path.Combine(_tempDirectory, "exclusive.log");
        using var first = new FileLogWriter(filePath);
        Assert.ThrowsExactly<IOException>(() =>
        {
            using var second = new FileLogWriter(filePath);
        });
    }

    [TestMethod]
    public void FileLogWriter_WithoutSharing_RejectsASecondWriter()
    {
        var options = new FileLogWriterOptions(Path.Combine(_tempDirectory, "locked.log")) { FileShare = FileShare.None };
        using var first = new FileLogWriter(options);
        Assert.ThrowsExactly<IOException>(() =>
        {
            using var second = new FileLogWriter(options);
        });
    }

    [TestMethod]
    public void FileLogWriter_DefaultSharing_AllowsAReader()
    {
        var filePath = Path.Combine(_tempDirectory, "readable.log");
        using var writer = new FileLogWriter(filePath);
        using var reader = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        Assert.IsTrue(reader.CanRead);
    }

    [TestMethod]
    [DataRow(FileShare.Write)]
    [DataRow(FileShare.ReadWrite)]
    public void FileLogWriter_ExplicitWriteSharing_IsAllowed(FileShare sharing)
    {
        using var writer = new FileLogWriter(new FileLogWriterOptions(Path.Combine(_tempDirectory, "shared.log"))
        {
            FileShare = sharing
        });
    }

    [TestMethod]
    public void FileLogWriter_StartupFailureHandlerThrows_StillClosesFile()
    {
        var filePath = Path.Combine(_tempDirectory, "startup.log");
        File.WriteAllText(filePath, "old");
        try
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => new FileLogWriter(new FileLogWriterOptions(filePath)
            {
                FailureMode = FileLogWriterFailureMode.Ignore,
                ArchiveFileNameFormatter = static _ => throw new IOException("Synthetic archive failure."),
                FailureHandler = static _ => throw new InvalidOperationException("Synthetic callback failure.")
            }));
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        }
        finally
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }

    [TestMethod]
    [DataRow(-3)]
    [DataRow(2)]
    public void FileLogWriter_RecordsOfAnotherDay_DoNotRollByInterval(int days)
    {
        var now = DateTimeOffset.UtcNow;
        var timeProvider = new MutableTimeProvider(now.AddDays(days));
        var memory = new MemoryLogWriter();
        var config = CreateConfig(memory);
        config.TimeProvider = timeProvider;
        LogManager.Initialize(config);
        LogManager.GetLogger("Tests.File.OtherDay").Info("record");
        LogManager.Shutdown();

        var filePath = Path.Combine(_tempDirectory, "app.log");
        config = CreateConfig(new FileLogWriter(new FileLogWriterOptions(filePath) { RollingInterval = FileRollingInterval.Daily }));
        config.TimeProvider = new MutableTimeProvider(now);
        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.OtherDay");
        for (var i = 0; i < 3; i++)
        {
            Assert.AreEqual(OperationStatus.Done, LogRecord.Read(memory.ToArray(), out var record, out _));
            logger.Dispatch(record);
            logger.Info("message");
        }

        LogManager.Shutdown();
        Assert.HasCount(6, File.ReadAllLines(Directory.GetFiles(_tempDirectory).Single()));
    }

    [TestMethod]
    public void FileLogWriter_ClockSetBack_RollsOnceAndThenEachDay()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var now = DateTimeOffset.UtcNow;
        var timeProvider = new MutableTimeProvider(now.AddYears(10));
        var config = CreateConfig(new FileLogWriter(new FileLogWriterOptions(filePath) { RollingInterval = FileRollingInterval.Daily }));
        config.TimeProvider = timeProvider;
        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.ClockSetBack");
        logger.Info("wrong clock");
        timeProvider.SetUtcNow(now);
        logger.Info("first day");
        logger.Info("first day");
        timeProvider.SetUtcNow(now.AddDays(1));
        logger.Info("second day");

        LogManager.Shutdown();
        CollectionAssert.AreEquivalent(new[] { 1, 1, 2 }, Directory.GetFiles(_tempDirectory).Select(static x => File.ReadAllLines(x).Length).ToArray());
    }

    [TestMethod]
    public void FileLogWriter_ContinuedFileOfPreviousDay_Rolls()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        File.WriteAllText(filePath, "old");
        File.SetLastWriteTimeUtc(filePath, DateTime.UtcNow.AddDays(-2));

        LogManager.Initialize(CreateConfig(new FileLogWriter(
            new FileLogWriterOptions(filePath) { RollOnStartup = false, RollingInterval = FileRollingInterval.Daily })));
        LogManager.GetLogger("Tests.File.PreviousDay").Info("new");
        LogManager.Shutdown();

        Assert.EndsWith("new", File.ReadAllLines(filePath).Single());
        Assert.HasCount(2, Directory.GetFiles(_tempDirectory));
    }

    [TestMethod]
    public void FileLogWriter_ArchiveTimestampMode_UsesConfiguredClock()
    {
        var fixedUtcTime = new DateTimeOffset(2026, 02, 08, 11, 22, 33, TimeSpan.Zero);
        var utcStamp = fixedUtcTime.UtcDateTime.ToString("yyyy-MM-dd-HH_mm_ss_fff", CultureInfo.InvariantCulture);
        var localStamp = fixedUtcTime.LocalDateTime.ToString("yyyy-MM-dd-HH_mm_ss_fff", CultureInfo.InvariantCulture);

        var utcDirectory = Path.Combine(_tempDirectory, "utc");
        Directory.CreateDirectory(utcDirectory);
        var utcFilePath = Path.Combine(utcDirectory, "app.log");
        var utcWriter = new FileLogWriter(
            new FileLogWriterOptions(utcFilePath)
            {
                AutoFlush = true,
                FileSizeLimitBytes = 1,
                ArchiveTimestampMode = FileArchiveTimestampMode.Utc
            });

        var utcConfig = CreateConfig(utcWriter);
        utcConfig.TimeProvider = new MutableTimeProvider(fixedUtcTime);
        LogManager.Initialize(utcConfig);
        var utcLogger = LogManager.GetLogger("Tests.File.Archive.Utc");
        utcLogger.Info("first");
        utcLogger.Info("second");
        LogManager.Shutdown();

        var utcArchive = Path.GetFileName(Directory.GetFiles(utcDirectory, "app.*.log").Single());
        Assert.IsTrue(utcArchive.Contains(utcStamp, StringComparison.Ordinal));

        var localDirectory = Path.Combine(_tempDirectory, "local");
        Directory.CreateDirectory(localDirectory);
        var localFilePath = Path.Combine(localDirectory, "app.log");
        var localWriter = new FileLogWriter(
            new FileLogWriterOptions(localFilePath)
            {
                AutoFlush = true,
                FileSizeLimitBytes = 1,
                ArchiveTimestampMode = FileArchiveTimestampMode.Local
            });

        var localConfig = CreateConfig(localWriter);
        localConfig.TimeProvider = new MutableTimeProvider(fixedUtcTime);
        LogManager.Initialize(localConfig);
        var localLogger = LogManager.GetLogger("Tests.File.Archive.Local");
        localLogger.Info("first");
        localLogger.Info("second");
        LogManager.Shutdown();

        var localArchive = Path.GetFileName(Directory.GetFiles(localDirectory, "app.*.log").Single());
        Assert.IsTrue(localArchive.Contains(localStamp, StringComparison.Ordinal));
    }

    [TestMethod]
    public void FileLogWriter_ArchiveFileNameFormatter_CanUseReadableDateTimeFormat()
    {
        var fixedUtcTime = new DateTimeOffset(2026, 02, 09, 19, 16, 3, TimeSpan.Zero);
        var expectedArchiveFileName = "output.2026-02-09-19_16_03.txt";
        var filePath = Path.Combine(_tempDirectory, "output.txt");

        var writer = new FileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true,
                FileSizeLimitBytes = 1,
                ArchiveFileNameFormatter = FileArchiveFileNameFormatters.DateTime
            });

        var config = CreateConfig(writer);
        config.TimeProvider = new MutableTimeProvider(fixedUtcTime);

        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.Archive.Format");
        logger.Info("first");
        logger.Info("second");
        LogManager.Shutdown();

        var archives = Directory.GetFiles(_tempDirectory, "output.*.txt", SearchOption.TopDirectoryOnly)
            .Select(Path.GetFileName)
            .ToArray();
        CollectionAssert.Contains(archives, expectedArchiveFileName);
    }

    [TestMethod]
    public void FileLogWriter_ArchiveFileNameFormatter_IgnoresSequence_StillProducesUniqueArchiveName()
    {
        var fixedUtcTime = new DateTimeOffset(2026, 02, 09, 19, 16, 3, TimeSpan.Zero);
        var filePath = Path.Combine(_tempDirectory, "output.txt");
        var collidingArchivePath = Path.Combine(_tempDirectory, "output.2026-02-09-19_16_03.txt");

        File.WriteAllText(collidingArchivePath, "collision");

        var writer = new FileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true,
                FileSizeLimitBytes = 1,
                ArchiveFileNameFormatter = static context => $"{context.BaseFileName}.{context.Timestamp.ToString("yyyy-MM-dd-HH_mm_ss", CultureInfo.InvariantCulture)}{context.Extension}"
            });

        var config = CreateConfig(writer);
        config.TimeProvider = new MutableTimeProvider(fixedUtcTime);

        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.Archive.Format.SequenceFallback");
        logger.Info("first");
        logger.Info("second");
        LogManager.Shutdown();

        Assert.IsTrue(File.Exists(collidingArchivePath), "The pre-existing archive should remain untouched.");

        var generatedArchives = Directory.GetFiles(_tempDirectory, "output.*.txt", SearchOption.TopDirectoryOnly)
            .Select(Path.GetFileName)
            .ToArray();
        Assert.IsTrue(generatedArchives.Any(name => string.Equals(name, "output.2026-02-09-19_16_03.1.txt", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void FileLogWriter_ArchiveFileNameFormatter_InvalidPath_Throws()
    {
        var filePath = Path.Combine(_tempDirectory, "output.txt");
        var writer = new FileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true,
                FileSizeLimitBytes = 1,
                ArchiveFileNameFormatter = static _ => "nested/output.txt"
            });

        var config = CreateConfig(writer);
        config.ThrowOnWriterError = true;
        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.Archive.InvalidFormatter");
        logger.Info("first");

        var exception = Assert.Throws<InvalidOperationException>(() => logger.Info("second"));
        Assert.IsNotNull(exception);
        StringAssert.Contains(exception.Message, "must return a file name, not a path");
        LogManager.Shutdown();
    }

    [TestMethod]
    public void FileLogWriter_UnexpectedException_DoesNotKeepLock()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var writer = new ThrowingFlushFileLogWriter(new FileLogWriterOptions(filePath) { AutoFlush = true });
        var config = CreateConfig(writer);
        config.ThrowOnWriterError = true;
        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.UnexpectedException");

        writer.IsFailing = true;
        Assert.Throws<InvalidOperationException>(() => logger.Info("first"));
        writer.IsFailing = false;

        // The lock is reentrant: only another thread can tell whether it was released
        var thread = new Thread(writer.Flush) { IsBackground = true };
        thread.Start();
        Assert.IsTrue(thread.Join(TimeSpan.FromSeconds(5)), "The writer is still locked");

        LogManager.Shutdown();
        File.Delete(filePath);
    }

    [TestMethod]
    public void FileLogWriter_FlushToDisk_UsesDurableFlushMode()
    {
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var writer = new TrackingFlushFileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true,
                FlushToDisk = true
            });

        LogManager.Initialize(CreateConfig(writer));
        var logger = LogManager.GetLogger("Tests.File.FlushToDisk");
        logger.Info("flush");
        LogManager.Shutdown();

        Assert.IsTrue(writer.FlushModes.Count > 0);
        Assert.IsTrue(writer.FlushModes.All(static x => x));
    }

    [TestMethod]
    public void FileLogWriterOptions_NullPath_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new FileLogWriterOptions((string)null!));
    }

    [TestMethod]
    public void FileLogWriterOptions_WhitespacePath_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new FileLogWriterOptions("   "));
    }

    [TestMethod]
    public void FileLogWriterOptions_UsesRestartFriendlyDefaults()
    {
        var options = new FileLogWriterOptions(Path.Combine(_tempDirectory, "app.log"));

        Assert.IsTrue(options.RollOnStartup);
        Assert.AreEqual(FileLogWriterOptions.DefaultRetainedFileCountLimit, options.RetainedFileCountLimit);
        Assert.AreEqual(31, options.RetainedFileCountLimit);
        Assert.IsNull(options.ArchiveFileNameFormatter);
    }

    [TestMethod]
    public void FileLogWriter_RollFile_HandlesArchiveNameCollision()
    {
        var fixedUtcTime = new DateTimeOffset(2026, 02, 09, 12, 30, 45, TimeSpan.Zero);
        var archiveStamp = fixedUtcTime.UtcDateTime.ToString("yyyy-MM-dd-HH_mm_ss_fff", CultureInfo.InvariantCulture);
        var filePath = Path.Combine(_tempDirectory, "app.log");
        var collidingArchivePath = Path.Combine(_tempDirectory, $"app.{archiveStamp}.log");

        var writer = new FileLogWriter(
            new FileLogWriterOptions(filePath)
            {
                AutoFlush = true,
                FileSizeLimitBytes = 1
            });

        var config = CreateConfig(writer);
        config.TimeProvider = new MutableTimeProvider(fixedUtcTime);

        LogManager.Initialize(config);
        var logger = LogManager.GetLogger("Tests.File.Roll.Collision");

        logger.Info("first");
        File.WriteAllText(collidingArchivePath, "collision");
        logger.Info("second");
        LogManager.Shutdown();

        var generatedArchive = Path.Combine(_tempDirectory, $"app.{archiveStamp}.1.log");
        Assert.IsTrue(File.Exists(collidingArchivePath), "The pre-created colliding archive should remain untouched.");
        Assert.IsTrue(File.Exists(generatedArchive), "Rolling should continue with next sequence suffix when archive name collides.");
    }

    private static LogManagerConfig CreateConfig(LogWriter writer)
    {
        return new LogManagerConfig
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
    }

    private sealed class MutableTimeProvider : TimeProvider
    {
        private DateTimeOffset _utcNow;

        public MutableTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public override DateTimeOffset GetUtcNow() => _utcNow;

        public void SetUtcNow(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }
    }

    private sealed class ThrowingFlushFileLogWriter(FileLogWriterOptions options) : FileLogWriter(options)
    {
        public volatile bool IsFailing;

        protected override void FlushStream(FileStream stream, bool flushToDisk)
        {
            if (IsFailing)
            {
                throw new InvalidOperationException("Unexpected");
            }

            base.FlushStream(stream, flushToDisk);
        }
    }

    private sealed class TrackingFlushFileLogWriter : FileLogWriter
    {
        public TrackingFlushFileLogWriter(FileLogWriterOptions options) : base(options)
        {
        }

        public List<bool> FlushModes { get; } = [];

        protected override void FlushStream(FileStream stream, bool flushToDisk)
        {
            FlushModes.Add(flushToDisk);
            base.FlushStream(stream, flushToDisk);
        }
    }

    private sealed class SyntheticFailureFileLogWriter : FileLogWriter
    {
        private int _failNextFlush;

        public SyntheticFailureFileLogWriter(FileLogWriterOptions options) : base(options)
        {
        }

        public void FailNextFlush() => Volatile.Write(ref _failNextFlush, 1);

        protected override void FlushStream(FileStream stream, bool flushToDisk)
        {
            if (Interlocked.Exchange(ref _failNextFlush, 0) != 0)
            {
                throw new IOException("Synthetic test failure.");
            }

            base.FlushStream(stream, flushToDisk);
        }
    }

    private sealed class PartialWriteFileStream(string filePath)
        : FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read)
    {
        private bool _failed;

        public override void Write(ReadOnlySpan<byte> buffer)
        {
            if (!_failed)
            {
                _failed = true;
                var prefixLength = Encoding.UTF8.GetString(buffer).IndexOf("whole-message", StringComparison.Ordinal);
                base.Write(buffer[..prefixLength]);
                base.Flush();
                throw new IOException("Synthetic disk full after a partial write.");
            }

            base.Write(buffer);
        }
    }

    private sealed class ReopenFailureFileLogWriter(FileLogWriterOptions options) : FileLogWriter(options)
    {
        public bool FailNextReopen { get; set; }

        protected override void FlushStream(FileStream stream, bool flushToDisk)
        {
            base.FlushStream(stream, flushToDisk);
            if (FailNextReopen)
            {
                FailNextReopen = false;
                stream.Dispose();
                File.Delete(FilePath);
                var directory = Path.GetDirectoryName(FilePath)!;
                Directory.Delete(directory);
                File.WriteAllText(directory, "A file temporarily prevents reopening the directory.");
            }
        }
    }
}
