# SwiftCollab

## Project overview

SwiftCollab is a .NET 10 console project for data structures and algorithms. The original baselines remain available for comparison:

- An unbalanced binary search tree
- A list-based API request priority queue
- Bubble sort
- A sequential `TaskExecutor` with no per-task exception handling

Activity 1 replaces the unbalanced tree with a self-balancing AVL tree. Activity 2 replaces the list-based priority queue with a thread-safe binary min-heap. Activity 3 replaces bubble sort with sequential and parallel merge sort. Activity 4 replaces the abort-on-failure task executor with a resilient sequential executor.

Public repository: [https://github.com/primedecho/SwiftCollab](https://github.com/primedecho/SwiftCollab)

Algorithm notes: [`docs/01-Baseline.md`](docs/01-Baseline.md), [`docs/02-Binary-Tree.md`](docs/02-Binary-Tree.md), [`docs/03-Task-Scheduling.md`](docs/03-Task-Scheduling.md), [`docs/04-Sorting-Optimization.md`](docs/04-Sorting-Optimization.md), [`docs/05-Task-Execution-Debugging.md`](docs/05-Task-Execution-Debugging.md)

Measured results: [`benchmarks/01-Baseline.md`](benchmarks/01-Baseline.md), [`benchmarks/01-Binary-Tree.md`](benchmarks/01-Binary-Tree.md), [`benchmarks/02-Priority-Queue.md`](benchmarks/02-Priority-Queue.md), [`benchmarks/03-Sorting.md`](benchmarks/03-Sorting.md), [`benchmarks/04-Task-Execution.md`](benchmarks/04-Task-Execution.md)

Consolidated performance report: [`docs/Performance-Report.md`](docs/Performance-Report.md)

Final testing record: [`docs/Final-Testing.md`](docs/Final-Testing.md)

## Application architecture

```text
SwiftCollab/
├── SwiftCollab.sln
├── SwiftCollab.App/                 C# console application
│   ├── Baseline/                    Original educational implementations
│   ├── Optimization/                AVL tree, min-heap, merge sort and resilient executor
│   ├── Benchmarks/                  Stopwatch runner and deterministic datasets
│   ├── ConsoleMenu.cs               Interactive demonstrations and performance reporting
│   └── Program.cs                   Console entry point
├── SwiftCollab.Tests/               NUnit test project
├── docs/
│   ├── 01-Baseline.md
│   ├── 02-Binary-Tree.md
│   ├── 03-Task-Scheduling.md
│   ├── 04-Sorting-Optimization.md
│   ├── 05-Task-Execution-Debugging.md
│   ├── Performance-Report.md
│   └── Final-Testing.md
├── benchmarks/
│   ├── 01-Baseline.md
│   ├── 01-Binary-Tree.md
│   ├── 02-Priority-Queue.md
│   ├── 03-Sorting.md
│   └── 04-Task-Execution.md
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
dotnet run --project SwiftCollab.App
```

With no arguments the application opens an interactive menu:

1. Demonstrate the optimized AVL tree
2. Demonstrate the optimized priority queue
3. Demonstrate the sorting algorithms
4. Demonstrate resilient task execution
5. Run performance comparisons
6. Exit

Invalid input is rejected and the menu is shown again. Option 5 runs the same comparison runners used by the command-line flags and prints the measured results.

The baseline demonstrations remain available with:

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

## Compare the original and heap priority queues

```powershell
dotnet run --project SwiftCollab.App -c Release -- --compare-priority-queue
```

The comparison uses the same API request datasets for both queues and records enqueue time, dequeue time, and total processing time.

## Compare bubble sort and merge sort

```powershell
dotnet run --project SwiftCollab.App -c Release -- --compare-sorting
```

The comparison gives bubble sort, sequential merge sort, and parallel merge sort a fresh copy of the same unsorted dataset. Dataset generation and result checks are excluded from the measured sorting time.

## Compare the original and resilient task executors

```powershell
dotnet run --project SwiftCollab.App -c Release -- --compare-task-execution
```

The comparison runs the same successful and mixed task lists through both executors and records completed tasks, failed tasks, retries, and execution time.

## Consolidated performance report

```powershell
dotnet build SwiftCollab.sln -c Release
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-binary-tree
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-priority-queue
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-sorting
dotnet run --project SwiftCollab.App -c Release --no-build -- --compare-task-execution
```

[`docs/Performance-Report.md`](docs/Performance-Report.md) consolidates the four activities, including theoretical complexity, measured Release timings, and the metrics that did not improve.

## Run tests

```powershell
dotnet test SwiftCollab.sln
```

The NUnit suite verifies the original baselines, the AVL tree, the heap priority queue, the merge-sort implementations, the resilient task executor, deterministic datasets, reduced benchmark runs, and every interactive menu option. [`docs/Final-Testing.md`](docs/Final-Testing.md) records the final correctness review, Release measurements, and known limitations.
