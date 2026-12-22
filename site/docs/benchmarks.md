---
title: "Benchmarks"
---

# Benchmarks

`XenoAtom.Logging.Benchmark` uses BenchmarkDotNet to compare `XenoAtom.Logging` with:

- `Microsoft.Extensions.Logging` version `11.0.0`
- `ZLogger` version `2.6.2`
- `ZeroLog` version `2.6.1`
- `Serilog` version `4.4.0`

## Results

The following tables summarize benchmark results as of `2026-12-22`.

> [!WARNING]
> 
> Do not treat these results as an absolute ranking. The goal is to verify that `XenoAtom.Logging` stays in the right performance tier, remains zero-allocation on targeted paths, and tracks progress over time. Libraries make different architectural trade-offs, so interpret end-to-end costs within these benchmark constraints.

All tables come from this machine:

```
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 9950X 4.30GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
```

All tables come from this machine:

```
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 9950X 4.30GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 10.0.405
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
```

### Sync suite (`LoggingSyncBenchmarks`)

{.table}
| Method                                             | Categories                   | Mean        | Error     | StdDev    | Ratio | RatioSD | Gen0   | Gen1   | Allocated | Alloc Ratio |
|--------------------------------------------------- |----------------------------- |------------:|----------:|----------:|------:|--------:|-------:|-------:|----------:|------------:|
| XenoAtom_Disabled                                  | Disabled                     |   0.9704 ns | 0.0191 ns | 0.0274 ns |  1.00 |    0.04 |      - |      - |         - |          NA |
| MicrosoftExtensions_Disabled                       | Disabled                     |  21.0243 ns | 0.1024 ns | 0.0958 ns | 21.68 |    0.57 | 0.0091 |      - |     152 B |          NA |
| ZLogger_Disabled                                   | Disabled                     |   2.1232 ns | 0.0118 ns | 0.0110 ns |  2.19 |    0.06 |      - |      - |         - |          NA |
| ZeroLog_Disabled                                   | Disabled                     |   0.2665 ns | 0.0234 ns | 0.0278 ns |  0.27 |    0.03 |      - |      - |         - |          NA |
| Serilog_Disabled                                   | Disabled                     |   9.9529 ns | 0.2115 ns | 0.2895 ns | 10.26 |    0.39 | 0.0091 |      - |     152 B |          NA |
|                                                    |                              |             |           |           |       |         |        |        |           |             |
| XenoAtom_Enabled_Exception                         | EnabledException             |  49.5436 ns | 0.9604 ns | 1.6820 ns |  1.00 |    0.05 |      - |      - |         - |          NA |
| MicrosoftExtensions_Enabled_Exception              | EnabledException             |  43.1374 ns | 0.2925 ns | 0.2736 ns |  0.87 |    0.03 | 0.0067 |      - |     112 B |          NA |
| ZLogger_Enabled_Exception                          | EnabledException             | 139.0777 ns | 1.7730 ns | 1.6584 ns |  2.81 |    0.10 | 0.0114 |      - |     192 B |          NA |
| ZeroLog_Enabled_Exception                          | EnabledException             |  60.6303 ns | 0.2510 ns | 0.2348 ns |  1.23 |    0.04 |      - |      - |         - |          NA |
| Serilog_Enabled_Exception                          | EnabledException             | 114.1919 ns | 1.0743 ns | 1.0049 ns |  2.31 |    0.08 | 0.0281 |      - |     472 B |          NA |
|                                                    |                              |             |           |           |       |         |        |        |           |             |
| XenoAtom_Enabled_Generated_Exception               | EnabledGeneratedException    |  48.7728 ns | 0.3460 ns | 0.3237 ns |  1.00 |    0.01 |      - |      - |         - |          NA |
| MicrosoftExtensions_Enabled_Generated_Exception    | EnabledGeneratedException    |  27.5228 ns | 0.1462 ns | 0.1368 ns |  0.56 |    0.00 | 0.0057 |      - |      96 B |          NA |
|                                                    |                              |             |           |           |       |         |        |        |           |             |
| XenoAtom_Enabled_Generated_Simple                  | EnabledGeneratedSimple       |  47.1983 ns | 0.1683 ns | 0.1574 ns |  1.00 |    0.00 |      - |      - |         - |          NA |
| MicrosoftExtensions_Enabled_Generated_Simple       | EnabledGeneratedSimple       |  26.9739 ns | 0.1155 ns | 0.1024 ns |  0.57 |    0.00 | 0.0048 |      - |      80 B |          NA |
|                                                    |                              |             |           |           |       |         |        |        |           |             |
| XenoAtom_Enabled_Simple_Interpolated               | EnabledSimpleInterpolated    |  43.5087 ns | 0.0653 ns | 0.0611 ns |  1.00 |    0.00 |      - |      - |         - |          NA |
| MicrosoftExtensions_Enabled_Simple_Interpolated    | EnabledSimpleInterpolated    |  26.1140 ns | 0.0887 ns | 0.0786 ns |  0.60 |    0.00 | 0.0048 |      - |      80 B |          NA |
| ZLogger_Enabled_Simple_Interpolated                | EnabledSimpleInterpolated    | 111.8146 ns | 0.5001 ns | 0.4678 ns |  2.57 |    0.01 | 0.0048 |      - |      80 B |          NA |
| ZeroLog_Enabled_Simple_Interpolated                | EnabledSimpleInterpolated    |  55.8368 ns | 0.1754 ns | 0.1640 ns |  1.28 |    0.00 |      - |      - |         - |          NA |
| Serilog_Enabled_Simple_Interpolated                | EnabledSimpleInterpolated    | 152.3217 ns | 1.1573 ns | 1.0825 ns |  3.50 |    0.02 | 0.0310 | 0.0064 |     520 B |          NA |
|                                                    |                              |             |           |           |       |         |        |        |           |             |
| XenoAtom_Enabled_Simple_NonInterpolated            | EnabledSimpleNonInterpolated |  41.3321 ns | 0.1103 ns | 0.0978 ns |  1.00 |    0.00 |      - |      - |         - |          NA |
| MicrosoftExtensions_Enabled_Simple_NonInterpolated | EnabledSimpleNonInterpolated |  11.7471 ns | 0.1272 ns | 0.0993 ns |  0.28 |    0.00 |      - |      - |         - |          NA |
| ZLogger_Enabled_Simple_NonInterpolated             | EnabledSimpleNonInterpolated |  83.3752 ns | 1.6779 ns | 3.1515 ns |  2.02 |    0.08 | 0.0072 |      - |     120 B |          NA |
| ZeroLog_Enabled_Simple_NonInterpolated             | EnabledSimpleNonInterpolated |  50.8652 ns | 0.1151 ns | 0.0961 ns |  1.23 |    0.00 |      - |      - |         - |          NA |
| Serilog_Enabled_Simple_NonInterpolated             | EnabledSimpleNonInterpolated |  73.5280 ns | 0.2810 ns | 0.2628 ns |  1.78 |    0.01 | 0.0138 |      - |     232 B |          NA |
|                                                    |                              |             |           |           |       |         |        |        |           |             |
| XenoAtom_Enabled_Structured                        | EnabledStructured            |  88.8801 ns | 0.2271 ns | 0.2125 ns |  1.00 |    0.00 |      - |      - |         - |          NA |
| MicrosoftExtensions_Enabled_Structured             | EnabledStructured            | 124.5812 ns | 0.4143 ns | 0.3672 ns |  1.40 |    0.01 | 0.0162 |      - |     272 B |          NA |
| ZLogger_Enabled_Structured                         | EnabledStructured            | 188.2912 ns | 1.2309 ns | 1.1514 ns |  2.12 |    0.01 | 0.0072 |      - |     120 B |          NA |
| ZeroLog_Enabled_Structured                         | EnabledStructured            | 112.8287 ns | 0.2583 ns | 0.2290 ns |  1.27 |    0.00 |      - |      - |         - |          NA |
| Serilog_Enabled_Structured                         | EnabledStructured            | 242.0594 ns | 2.0213 ns | 1.8907 ns |  2.72 |    0.02 | 0.0558 |      - |     936 B |          NA |

### Async suite (`LoggingAsyncBenchmarks`)

These calls hand the message to another thread, so the time depends on the cores that the system gives to both threads. Differences
smaller than the standard deviation mean nothing.

{.table}
| Method                            | Categories             | Mean     | Error    | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|---------------------------------- |----------------------- |---------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
| XenoAtom_Async_Enabled_Exception  | AsyncEnabledException  | 214.0 ns | 15.71 ns | 46.33 ns |  1.07 |    0.40 |      - |         - |          NA |
| ZLogger_Async_Enabled_Exception   | AsyncEnabledException  | 250.3 ns |  5.02 ns | 11.74 ns |  1.25 |    0.38 | 0.0114 |     192 B |          NA |
| ZeroLog_Async_Enabled_Exception   | AsyncEnabledException  | 141.1 ns |  4.63 ns | 13.43 ns |  0.70 |    0.22 |      - |         - |          NA |
|                                   |                        |          |          |          |       |         |        |           |             |
| XenoAtom_Async_Enabled_Structured | AsyncEnabledStructured | 203.5 ns |  8.98 ns | 26.35 ns |  1.02 |    0.19 |      - |         - |          NA |
| ZLogger_Async_Enabled_Structured  | AsyncEnabledStructured | 288.5 ns |  4.44 ns |  3.94 ns |  1.44 |    0.19 | 0.0072 |     120 B |          NA |
| ZeroLog_Async_Enabled_Structured  | AsyncEnabledStructured | 238.7 ns | 15.94 ns | 46.24 ns |  1.19 |    0.28 |      - |         - |          NA |

### Core suite (`XenoAtom.Logging` alone)

Log calls in synchronous mode:

{.table}
| Method       |       Mean |     Error |    StdDev |   Gen0 | Allocated |
|--------------|-----------:|----------:|----------:|-------:|----------:|
| Disabled     |  0.6588 ns | 0.0069 ns | 0.0065 ns |      - |         - |
| Text         | 38.1669 ns | 0.2368 ns | 0.1977 ns |      - |         - |
| Interpolated | 77.7744 ns | 0.2358 ns | 0.2090 ns |      - |         - |
| Properties   | 55.1731 ns | 0.2147 ns | 0.2008 ns |      - |         - |
| BeginScope   | 39.0639 ns | 0.6445 ns | 0.7673 ns | 0.0129 |     216 B |
| InScope      | 38.8037 ns | 0.0934 ns | 0.0729 ns |      - |         - |
| Generated    | 48.4917 ns | 0.1044 ns | 0.0976 ns |      - |         - |
| ThreeWriters | 39.4025 ns | 0.2290 ns | 0.2142 ns |      - |         - |

Time per message when threads log without a pause. `AsyncBlock` includes the time to write all messages; `AsyncDrop`
measures a queue that stays full and drops messages:

{.table}
| Method     | ThreadCount |     Mean |     Error |    StdDev |   Median | Allocated |
|------------|-------------|---------:|----------:|----------:|---------:|----------:|
| Sync       | 1           | 44.13 ns |  0.107 ns |  0.089 ns | 44.12 ns |         - |
| AsyncBlock | 1           | 76.63 ns |  0.184 ns |  0.154 ns | 76.67 ns |         - |
| AsyncDrop  | 1           | 11.11 ns |  0.029 ns |  0.027 ns | 11.11 ns |         - |
| Sync       | 8           | 22.78 ns |  0.867 ns |  2.555 ns | 21.19 ns |         - |
| AsyncBlock | 8           | 98.38 ns | 11.092 ns | 32.704 ns | 76.63 ns |         - |
| AsyncDrop  | 8           | 16.78 ns |  0.356 ns |  0.951 ns | 16.38 ns |         - |

Binary records and the writers for constrained systems:

{.table}
| Method       |      Mean |    Error |   StdDev | Allocated |
|--------------|----------:|---------:|---------:|----------:|
| LogAndEncode | 131.20 ns | 0.426 ns | 0.398 ns |         - |
| MemoryWriter | 163.85 ns | 0.164 ns | 0.137 ns |         - |
| AsyncWriter  | 121.86 ns | 0.278 ns | 0.232 ns |         - |
| Read         |  65.64 ns | 0.354 ns | 0.331 ns |         - |
| Dispatch     | 120.44 ns | 0.653 ns | 0.611 ns |         - |

## Project location

- Benchmark project: `src/XenoAtom.Logging.Benchmark/`
- Benchmark classes:
  - `src/XenoAtom.Logging.Benchmark/LoggingSyncBenchmarks.cs`
  - `src/XenoAtom.Logging.Benchmark/LoggingAsyncBenchmarks.cs`
  - `src/XenoAtom.Logging.Benchmark/LoggingCoreBenchmarks.cs` (`XenoAtom.Logging` only)

## Run

From repository root:

```sh
dotnet run --project src/XenoAtom.Logging.Benchmark/XenoAtom.Logging.Benchmark.csproj -c Release
```

Run only one scenario category:

```sh
dotnet run --project src/XenoAtom.Logging.Benchmark/XenoAtom.Logging.Benchmark.csproj -c Release -- --anyCategories EnabledStructured
```

Run one benchmark method:

```sh
dotnet run --project src/XenoAtom.Logging.Benchmark/XenoAtom.Logging.Benchmark.csproj -c Release -- --filter *XenoAtom_Enabled_Structured*
```

Run only async-consumer scenarios:

```sh
dotnet run --project src/XenoAtom.Logging.Benchmark/XenoAtom.Logging.Benchmark.csproj -c Release -- --anyCategories AsyncEnabledStructured AsyncEnabledException
```

Run preset suites (implemented in `src/XenoAtom.Logging.Benchmark/Program.cs`):

```sh
dotnet run --project src/XenoAtom.Logging.Benchmark/XenoAtom.Logging.Benchmark.csproj -c Release -- --suite comparison
dotnet run --project src/XenoAtom.Logging.Benchmark/XenoAtom.Logging.Benchmark.csproj -c Release -- --suite async
```

List available suites/aliases:

```sh
dotnet run --project src/XenoAtom.Logging.Benchmark/XenoAtom.Logging.Benchmark.csproj -c Release -- --list-suites
```

## Scenarios

Benchmarks are grouped by category:

- `Disabled`
- `EnabledSimpleNonInterpolated`
- `EnabledSimpleInterpolated`
- `EnabledStructured`
- `EnabledGeneratedSimple`
- `EnabledException`
- `EnabledGeneratedException`
- `AsyncEnabledStructured`
- `AsyncEnabledException`
- `CoreRecord`: encoding, reading and dispatching of binary records
- `CoreSync`: log calls of `XenoAtom.Logging` alone, with properties, in a scope and with several writers
- `CoreThroughput`: 1 and 8 threads that log at the same time, in synchronous mode, in asynchronous mode until the writer received everything, and with a full queue that drops messages

Preset suite names:

- `comparison` (aliases: `sync`)
- `async`
- `core`: use it to compare two versions of `XenoAtom.Logging`

Each category that compares libraries measures the same logical logging operation for each participating library.

Benchmark classes use explicit `SimpleJob` settings to keep runs stable and avoid unbounded auto-scaling per iteration.

## Fairness strategy

To keep comparisons fair:

- No filesystem or console I/O is performed.
- Each library is configured with an in-memory/no-op sink.
- Enabled benchmarks still force each sink to consume the rendered message payload, so we measure logging + message materialization, not just level checks.
- Disabled benchmarks use the same category names and thresholds across all libraries (`Bench.Enabled` and `Bench.Disabled`).
- Async categories include only libraries with native asynchronous infrastructure and route payload lengths through an asynchronous consumer queue to compare call-site overhead under sink pressure.
- Async consumer queues are bounded and drop on overflow to prevent unbounded memory growth from benchmark harness backpressure.

## Notes

- Different libraries use different architectures (sync vs async pipelines, template handling, interpolation handlers, etc.); interpret results as *end-to-end call cost under equivalent constraints*, not as a universal ranking.
- Run benchmarks on an idle machine and repeat multiple times before drawing conclusions.
