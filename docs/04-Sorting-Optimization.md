# Sorting optimization

Activity 3 replaces the original bubble sort with merge sort. The baseline remains in [`SwiftCollab.App/Baseline/BubbleSort.cs`](../SwiftCollab.App/Baseline/BubbleSort.cs). The optimized implementations are:

- [`SwiftCollab.App/Optimization/MergeSort.cs`](../SwiftCollab.App/Optimization/MergeSort.cs)
- [`SwiftCollab.App/Optimization/ParallelMergeSort.cs`](../SwiftCollab.App/Optimization/ParallelMergeSort.cs)

Measured results are in [`benchmarks/03-Sorting.md`](../benchmarks/03-Sorting.md).

## Original limitation

`BubbleSort` uses nested loops and adjacent swaps. It always performs O(n²) comparisons, including on already sorted input, because it has no early exit. That cost grows quickly as the dataset size increases.

## Sequential merge sort

`MergeSort` is implemented explicitly:

1. Split the current range into two halves.
2. Recursively sort each half.
3. Merge the two sorted halves into ascending order.

The recursion depth is O(log n), and each level merges O(n) values, so the worst-case time is O(n log n). The same bound applies to already sorted, reverse-sorted, and randomly ordered input.

### Reusable temporary buffer

Each merge copies the active range into a temporary buffer, then writes the merged values back to the original array. The buffer is allocated once for the whole sort and reused by every recursive merge. The implementation does not allocate a fresh array at every call.

The `MergeSort` instance keeps that buffer and can reuse it across later sorts when the next array is not larger.

Auxiliary memory is O(n) for the buffer, plus O(log n) recursion stack.

### Input handling

The sequential and parallel implementations:

- leave empty arrays unchanged
- leave single-element arrays unchanged
- sort duplicate values
- sort negative integers
- sort already sorted input
- sort reverse-sorted input

The merge step takes from the left half when the two front values are equal. That keeps equal values in their original relative order.

## Parallel merge sort

`ParallelMergeSort` uses the same merge routine. After splitting a range, it may sort the two halves concurrently.

Two controls bound the extra work:

| Setting | Default | Purpose |
| --- | --- | --- |
| `ParallelThreshold` | 2,048 | Ranges shorter than this stay sequential |
| `MaxDegreeOfParallelism` | Processor count | Caps concurrent tasks and parallel recursion depth |

The parallel depth limit is `floor(log2(MaxDegreeOfParallelism))`. That creates about one leaf task per allowed worker instead of a task for every merge.

### Non-overlapping writes

The left recursive call owns `[left, middle]`. The right recursive call owns `[middle + 1, right]`. Each call also uses the matching slice of the shared buffer. Those ranges do not overlap, so the two tasks never write the same array or buffer indexes.

The merge step starts only after both halves have finished. It is sequential and is the only writer of the combined range at that moment.

## When parallel sorting may be slower

Parallel merge sort is not automatically faster.

- Small arrays finish before task scheduling pays for itself.
- A low threshold creates many tiny tasks.
- The final merges remain sequential, so extra cores cannot remove all of the work.
- On this machine, datasets smaller than the 2,048 threshold stay fully sequential. Parallel and sequential times are then essentially the same.
- Parallel runs can also show more variance because they depend on thread-pool scheduling.

Use the parallel version for sufficiently large arrays. Keep the sequential version for small arrays and for environments where extra threads are undesirable.

## Theoretical complexity

| Algorithm | Best time | Average time | Worst time | Auxiliary memory |
| --- | --- | --- | --- | --- |
| Bubble sort | O(n²) | O(n²) | O(n²) | O(1) |
| Sequential merge sort | O(n log n) | O(n log n) | O(n log n) | O(n) |
| Parallel merge sort | O(n log n) work | O(n log n) work | O(n log n) work | O(n) shared buffer |

Bubble sort uses less extra memory, but its quadratic time dominates once the dataset is more than a few hundred values.

## Development decisions

- Bubble sort was kept unchanged as the baseline.
- Merge sort was written directly, including the split, recursion, and merge.
- One reusable buffer removes per-merge allocations.
- Parallelism is optional and bounded by a threshold and a maximum degree of parallelism.
- Parallel halves write disjoint ranges.
- Benchmarks clone the same unsorted dataset for every algorithm and time only the sort call. Dataset generation, cloning, and result checks stay outside the stopwatch.

## Verification

```powershell
dotnet build SwiftCollab.sln
dotnet test SwiftCollab.sln
dotnet run --project SwiftCollab.App -c Release -- --compare-sorting
```

The NUnit suite checks that bubble sort, sequential merge sort, and parallel merge sort produce identical correct results for empty arrays, single-element arrays, duplicates, negative integers, sorted input, reverse-sorted input, and deterministic shuffled datasets.
