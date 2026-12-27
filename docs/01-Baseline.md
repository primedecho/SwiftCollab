# Original algorithm baselines

This stage records the original SwiftCollab implementations. The four exercises are intentionally inefficient or non-resilient. Later stages can replace them with optimized or more robust designs and compare against these baselines.

The implementations live in [`SwiftCollab.App/Baseline/`](../SwiftCollab.App/Baseline/). Preserved copies of the original source files are in [`baseline/`](../baseline/). Measured timings are in [`benchmarks/01-Baseline.md`](../benchmarks/01-Baseline.md).

No balancing, heap, faster sort, or per-task recovery has been added.

## 1. Unbalanced binary search tree

### Original design

`BinarySearchTreeNode` stores:

- an integer `Value`
- a `Left` child
- a `Right` child

`UnbalancedBinarySearchTree` supports:

- recursive insertion
- recursive search
- in-order traversal
- a height measurement used only to show tree shape

Insertion walks left when the new value is smaller and right when it is larger. Duplicate values are ignored. Search uses the same ordering. In-order traversal visits left subtree, node, then right subtree, so it returns values in sorted order.

The tree never rotates or otherwise restores balance. If values arrive already sorted, every new node becomes a right child and the tree degenerates into a linked list.

### Expected complexity

| Operation | Average case, reasonably mixed input | Worst case, already-sorted input |
| --- | --- | --- |
| Insert | O(log n) | O(n) |
| Search | O(log n) | O(n) |
| In-order traversal | O(n) | O(n) |
| Height | O(n) | O(n) |

Space complexity is O(n) for the nodes plus O(h) recursion stack, where `h` is the tree height. In the degenerate case `h = n`.

### Known limitations

- Sorted or nearly sorted insertion produces height `n`, so later searches also take linear time.
- Recursive insertion and search can overflow the call stack on a large degenerate tree.
- Duplicate values are discarded, so the tree is a set rather than a multiset.
- There is no delete operation, parent pointer, or self-balancing logic.
- Search is a basic recursive walk. It exists so a later balanced implementation can be compared against the same interface.

## 2. List-based API request priority queue

### Original design

`ApiRequest` contains:

- `Endpoint`
- `Priority`

Lower numerical priority values represent higher-priority requests. Priority `1` is processed before priority `5`.

`ListBasedPriorityQueue` stores requests in a `List<ApiRequest>`:

1. `Enqueue` appends the new request.
2. The entire list is sorted by `Priority` after every insertion.
3. `Dequeue` removes and returns the first element.

`List.Sort` is not a stable sort. Requests that share a priority may change relative order after a later insertion.

### Expected complexity

| Operation | Complexity |
| --- | --- |
| Enqueue | O(n log n) because the whole list is sorted after the append |
| Dequeue | O(n) because removing the first list element shifts the remaining items |
| Peek | O(1) |
| Count / empty check | O(1) |

Inserting `n` requests and then dequeuing all of them costs about O(n² log n) for the repeated full sorts, plus O(n²) for the dequeue shifts.

### Known limitations

- Sorting the complete collection after every insert repeats work that a binary heap would avoid.
- Dequeue from the front of a `List<T>` is linear because later elements move down by one index.
- Equal priorities are not guaranteed to remain in arrival order.
- The queue is not thread-safe.
- A later optimized implementation can keep the same `ApiRequest` model and priority rule while changing the storage strategy.

## 3. Bubble sort

### Original design

`BubbleSort.Sort` orders an `int[]` in place with nested loops:

- the outer loop performs `n - 1` passes
- the inner loop compares adjacent elements
- a pair is swapped when the left value is greater than the right value

Each completed pass moves the next-largest remaining value to its final position, so the inner loop can stop one element earlier on each pass. The algorithm does **not** stop early when a pass makes no swaps.

### Expected complexity

| Case | Time | Extra space |
| --- | --- | --- |
| Best | O(n²) | O(1) |
| Average | O(n²) | O(1) |
| Worst | O(n²) | O(1) |

Because there is no swapped-flag exit, already-sorted input still performs the full nested-loop comparison count of `n(n - 1) / 2`.

### Known limitations

- Quadratic time makes bubble sort unsuitable for large datasets.
- Adjacent swapping performs more writes than insertion sort or an efficient comparison sort on typical inputs.
- The implementation sorts only `int[]` values.
- It is stable, but that is incidental; the baseline exists as the slow comparison point for a later sorting stage.

## 4. Original TaskExecutor

### Original design

`TaskExecutor` stores task names in a `Queue<string?>` and executes them sequentially:

1. Dequeue the next task.
2. Reject a null task with an exception.
3. Reject a task whose name contains `"Fail"` with an exception.
4. Record every successful task in execution order.

Execution has **no per-task exception handling**. If one task fails, the exception leaves `ExecuteAll`, and any tasks still in the queue remain unprocessed.

### Expected complexity

| Operation | Complexity |
| --- | --- |
| Enqueue | O(1) amortized |
| Execute one task | O(k) for the `"Fail"` substring scan, where `k` is the task-name length |
| Execute all successful tasks | O(n · k) |

Space complexity is O(n) for the queued and recorded task names.

### Known limitations

- A single null or failing task aborts the remaining queue.
- There is no retry, skip, isolation, logging policy, or partial-success result.
- Tasks run strictly one after another on the calling thread.
- `"Fail"` matching is ordinal and case-sensitive.
- The executor models reliability, not CPU-bound work. The baseline timing mainly measures queueing and string checks.

## Benchmark framework

The reproducible measurement code lives in [`SwiftCollab.App/Benchmarks/`](../SwiftCollab.App/Benchmarks/).

- `DeterministicDatasets` builds the same integers, API requests, and task names from a fixed seed.
- `StopwatchBenchmark` times wall-clock execution with `Stopwatch`.
- Warm-up runs are discarded before the measured runs.
- Each measured run repeats the same operation on the same dataset.
- `BaselineBenchmarkRunner` verifies that each baseline produced the expected result after timing.

Default measurement settings:

| Setting | Value |
| --- | --- |
| Seed | `20261227` |
| Warm-up runs discarded | 8 |
| Measured runs | 10 |
| BST size | 2,000 |
| Priority-queue size | 1,500 |
| Bubble-sort size | 2,500 |
| Task count | 20,000 |

Run the demonstrations and the official baseline measurements with:

```powershell
dotnet run --project SwiftCollab.App -- --demo
dotnet run --project SwiftCollab.App -c Release -- --measure-baseline
```

## Verification

The NUnit suite covers tree insertion, search, in-order traversal, and degenerate height; priority-queue ordering; bubble-sort correctness; TaskExecutor success and abort behavior; dataset reproducibility; and a reduced benchmark run.

```powershell
dotnet build SwiftCollab.sln
dotnet test SwiftCollab.sln
```
