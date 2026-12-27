# SwiftCollab

## Project overview

SwiftCollab is a .NET 10 console project for data structures and algorithms. The original baselines remain available for comparison:

- An unbalanced binary search tree
- A list-based API request priority queue
- Bubble sort
- A sequential `TaskExecutor` with no per-task exception handling

Activity 1 replaces the unbalanced tree with a self-balancing AVL tree. Later stages will optimize the remaining baselines.

Public repository: [https://github.com/primedecho/SwiftCollab](https://github.com/primedecho/SwiftCollab)

Algorithm notes: [`docs/01-Baseline.md`](docs/01-Baseline.md), [`docs/02-Binary-Tree.md`](docs/02-Binary-Tree.md)

Measured results: [`benchmarks/01-Baseline.md`](benchmarks/01-Baseline.md), [`benchmarks/01-Binary-Tree.md`](benchmarks/01-Binary-Tree.md)

## Application architecture

```text
SwiftCollab/
├── SwiftCollab.sln
├── SwiftCollab.App/                 C# console application
│   ├── Baseline/                    Original educational implementations
│   ├── Optimization/                Self-balancing AVL tree
│   └── Benchmarks/                  Stopwatch runner and deterministic datasets
├── SwiftCollab.Tests/               NUnit test project
├── docs/
│   ├── 01-Baseline.md
│   └── 02-Binary-Tree.md
├── benchmarks/
│   ├── 01-Baseline.md
│   └── 01-Binary-Tree.md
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

## Compare the original and AVL trees

```powershell
dotnet run --project SwiftCollab.App -c Release -- --compare-binary-tree
```

The comparison uses the same shuffled, sorted, and reverse-sorted datasets for both trees and records insertion time, search time, and height. It discards 20 warm-up runs before the 10 measured runs.

## Run tests

```powershell
dotnet test SwiftCollab.sln
```

The NUnit suite verifies the original baselines, the AVL tree, including the four rotation cases and AVL invariants, deterministic datasets, and reduced benchmark runs.
