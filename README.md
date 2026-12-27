# SwiftCollab

## Project overview

SwiftCollab is a .NET 10 console project for data structures and algorithms. The current stage records original, intentionally inefficient or non-resilient baselines for:

- An unbalanced binary search tree
- A list-based API request priority queue
- Bubble sort
- A sequential `TaskExecutor` with no per-task exception handling

Optimized implementations are deferred to later stages.

Public repository: [https://github.com/primedecho/SwiftCollab](https://github.com/primedecho/SwiftCollab)

Algorithm notes: [`docs/01-Baseline.md`](docs/01-Baseline.md)

Measured baseline results: [`benchmarks/01-Baseline.md`](benchmarks/01-Baseline.md)

## Application architecture

```text
SwiftCollab/
├── SwiftCollab.sln
├── SwiftCollab.App/                 C# console application
│   ├── Baseline/                    Original educational implementations
│   └── Benchmarks/                  Stopwatch runner and deterministic datasets
├── SwiftCollab.Tests/               NUnit test project
├── docs/
│   └── 01-Baseline.md
├── benchmarks/
│   └── 01-Baseline.md
├── submission/                      Submission artifacts
├── baseline/                        Preserved original source copies
├── global.json
├── .gitignore
└── README.md
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

The repository pins SDK `10.0.405` in `global.json`.

## Build

```powershell
dotnet restore SwiftCollab.sln
dotnet build SwiftCollab.sln
```

## Run the application

```powershell
dotnet run --project SwiftCollab.App -- --demo
```

## Measure the original baselines

```powershell
dotnet run --project SwiftCollab.App -c Release -- --measure-baseline
```

The benchmark command uses `Stopwatch`, a fixed seed of `20261227`, 8 discarded warm-up runs, and 10 measured runs.

## Run tests

```powershell
dotnet test SwiftCollab.sln
```

The NUnit suite verifies the original tree, priority queue, bubble sort, task executor, deterministic datasets, and a reduced benchmark run.
