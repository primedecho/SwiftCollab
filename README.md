# SwiftCollab

## Project overview

SwiftCollab is a .NET 10 console project for the Coursera Data Structures and Algorithms assignment. It keeps the original educational baselines and adds optimized or corrected implementations that can be demonstrated, tested, and compared:

- An unbalanced binary search tree, replaced by a self-balancing AVL tree
- A list-based API request priority queue, replaced by a thread-safe binary min-heap
- Bubble sort, replaced by sequential and parallel merge sort
- A sequential `TaskExecutor` that aborted on the first failure, replaced by a resilient executor with validation, logging, and bounded retries

The original sources remain in `SwiftCollab.App/Baseline/` and `baseline/`. The optimized sources live in `SwiftCollab.App/Optimization/`.

Public repository: [https://github.com/primedecho/SwiftCollab](https://github.com/primedecho/SwiftCollab)

Algorithm notes: [`docs/01-Baseline.md`](docs/01-Baseline.md), [`docs/02-Binary-Tree.md`](docs/02-Binary-Tree.md), [`docs/03-Task-Scheduling.md`](docs/03-Task-Scheduling.md), [`docs/04-Sorting-Optimization.md`](docs/04-Sorting-Optimization.md), [`docs/05-Task-Execution-Debugging.md`](docs/05-Task-Execution-Debugging.md)

Measured results: [`benchmarks/01-Baseline.md`](benchmarks/01-Baseline.md), [`benchmarks/01-Binary-Tree.md`](benchmarks/01-Binary-Tree.md), [`benchmarks/02-Priority-Queue.md`](benchmarks/02-Priority-Queue.md), [`benchmarks/03-Sorting.md`](benchmarks/03-Sorting.md), [`benchmarks/04-Task-Execution.md`](benchmarks/04-Task-Execution.md)

Consolidated performance report: [`docs/Performance-Report.md`](docs/Performance-Report.md)

Final testing record: [`docs/Final-Testing.md`](docs/Final-Testing.md)

LLM contribution reflection: [`REFLECTION.md`](REFLECTION.md)

Coursera submission files: [`submission/README.md`](submission/README.md)

## Technologies

| Technology | Use |
| --- | --- |
| .NET 10 / C# | Application, algorithms, and console menu |
| .NET SDK 10.0.405 | Pinned in `global.json` |
| NUnit 4.3.2 | Automated tests |
| `System.Diagnostics.Stopwatch` | Reproducible wall-clock benchmarks |
| `Microsoft.Extensions.Logging` 10.0.16 | Structured logging in the resilient executor |
| Git / GitHub | Source control and public repository |

## Algorithm implementations

| Activity | Baseline | Optimized or corrected implementation |
| --- | --- | --- |
| Binary tree | `UnbalancedBinarySearchTree` | `AvlTree` with cached heights, rotations, iterative search, and in-order traversal |
| Task scheduling | `ListBasedPriorityQueue` | `HeapPriorityQueue`, an explicit binary min-heap with sequence numbers, batch enqueue, and a lock |
| Sorting | `BubbleSort` | `MergeSort` and `ParallelMergeSort` with one reusable buffer |
| Task execution | `TaskExecutor` | `ResilientTaskExecutor` with input validation, per-task exception handling, logging, statistics, and bounded retries |

The AVL tree ignores duplicate integers, matching the baseline set behavior. The heap processes lower numerical priorities first and keeps equal-priority requests in arrival order. Merge sort handles empty arrays, duplicates, and negative values. The resilient executor rejects null, empty, and whitespace task names, retries only transient failures, and continues after permanent or unexpected errors.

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
├── submission/                      Coursera submission files
├── baseline/                        Preserved original source copies
├── REFLECTION.md
├── global.json
├── .gitignore
└── README.md
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

The repository pins SDK `10.0.405` in `global.json`.

## Running instructions

Build the solution:

```powershell
dotnet restore SwiftCollab.sln
dotnet build SwiftCollab.sln
```

Run the interactive menu:

```powershell
dotnet run --project SwiftCollab.App
```

Menu options:

1. Demonstrate the optimized AVL tree
2. Demonstrate the optimized priority queue
3. Demonstrate the sorting algorithms
4. Demonstrate resilient task execution
5. Run performance comparisons
6. Exit

Invalid input is rejected and the menu is shown again. Option 5 runs the same comparison runners used by the command-line flags.

The baseline demonstrations remain available with:

```powershell
dotnet run --project SwiftCollab.App -- --demo
```

Release comparison commands:

```powershell
dotnet run --project SwiftCollab.App -c Release -- --measure-baseline
dotnet run --project SwiftCollab.App -c Release -- --compare-binary-tree
dotnet run --project SwiftCollab.App -c Release -- --compare-priority-queue
dotnet run --project SwiftCollab.App -c Release -- --compare-sorting
dotnet run --project SwiftCollab.App -c Release -- --compare-task-execution
```

## Testing instructions

```powershell
dotnet test SwiftCollab.sln
```

The NUnit suite verifies the original baselines, the AVL tree, the heap priority queue, the merge-sort implementations, the resilient task executor, deterministic datasets, reduced benchmark runs, and every interactive menu option. [`docs/Final-Testing.md`](docs/Final-Testing.md) records the final correctness review, Release measurements, and known limitations.

## Performance comparison

Comparisons use deterministic datasets with seed `20261227`, discarded warm-up runs, and 10 measured runs. Reported medians are the average of the two central ordered values. Full methodology and verified Release measurements are in [`docs/Performance-Report.md`](docs/Performance-Report.md).

Verified Release medians from final testing:

| Comparison | Baseline | Optimized or corrected | Result |
| --- | --- | --- | --- |
| Sorted 2,000-value tree insertion | 4.665 ms | 0.079 ms | AVL tree faster |
| Sorted 2,000-value tree height | 2000 | 11 | AVL tree stayed logarithmic |
| Shuffled 2,000-value tree insertion | 0.202 ms | 0.559 ms | AVL tree slower on already short mixed input |
| 1,500-request enqueue | 14.388 ms | 0.132 ms | Heap faster |
| 1,500-request dequeue | 0.114 ms | 0.538 ms | Locked heap slower on a small drain |
| 10,000-value shuffled sort | Bubble sort 36.399 ms | Sequential merge 0.515 ms; parallel merge 0.250 ms | Merge sort faster |
| 500-value shuffled sort | Sequential merge 0.046 ms | Parallel merge 0.048 ms | Parallel merge not faster |
| 20,000 successful tasks | 0.243 ms | 3.504 ms | Resilient executor slower, but completed the mixed failure workload without crashing |

## Time and space complexities

| Structure or algorithm | Time | Extra space |
| --- | --- | --- |
| Unbalanced BST insert/search, mixed input | O(log n) average | O(n) nodes |
| Unbalanced BST insert/search, sorted input | O(n) | O(n) nodes |
| AVL insert/search | O(log n) worst case | O(n) nodes, plus a cached height on each node |
| AVL rotation / balance factor | O(1) | O(1) |
| List priority queue enqueue | O(n log n) | O(n) |
| List priority queue dequeue | O(n) | O(1) extra besides the list |
| Binary min-heap enqueue/dequeue | O(log n) heap work | O(n) entries, plus a sequence number |
| Binary min-heap peek | O(1) | O(1) |
| Heap batch enqueue of k items into a queue of size n | O(n + k) | O(n + k) |
| Bubble sort | O(n²) best, average, and worst | O(1) |
| Sequential merge sort | O(n log n) best, average, and worst | O(n) reusable buffer |
| Parallel merge sort | O(n log n) work | O(n) shared buffer |
| Successful sequential task execution | O(n · k) in task count and name length | O(n) |

## Known limitations

- AVL and baseline trees store unique integers only. Duplicate inserts are ignored. There is no delete operation.
- The list-based baseline queue is unsynchronized and does not preserve equal-priority order.
- Heap operations take one lock. That makes the queue thread-safe and can make a small drain slower than the unsynchronized baseline.
- `EnqueueRange` heapifies the whole queue, so a batch added to a non-empty queue costs O(n + k).
- Parallel merge sort uses a default threshold of 2,048. Smaller arrays stay sequential unless a caller lowers the threshold.
- Merge sort uses O(n) extra memory. Bubble sort uses O(1) extra memory and remains quadratic.
- The original task executor still aborts on null or `"Fail"` names. That behavior is retained as the baseline.
- `ResilientTaskExecutor.RejectedCount` accumulates for the lifetime of the executor instance.
- The default task runner treats names containing `"Fail"`, `"Transient"`, or `"Crash"` as special cases. It is a deterministic demonstration runner.
- Timings are machine-specific wall-clock measurements. They confirm the implementation on this environment.
