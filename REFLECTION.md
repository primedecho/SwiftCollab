# LLM contribution reflection

LLM assistance was used throughout SwiftCollab as a coding and review partner. The assignment requirements, algorithm choices, and acceptance checks remained the controlling constraints. Suggestions were kept only when they matched the required data structure, compiled, passed tests, and agreed with measured results.

The tool contributions were practical: drafting implementations, generating tests, running `dotnet build`, `dotnet test`, and Release benchmarks, and writing documentation from those results. Development decisions that stayed in the final project are recorded below.

## 1. Binary tree balancing, search and rotations

Useful suggestions:

- Replace the degenerate unbalanced BST with an AVL tree rather than only rewriting search.
- Cache height on each node so balance checks stay O(1).
- Implement the four rotation cases explicitly and rewire existing nodes instead of allocating replacements.
- Make AVL search iterative, as the assignment requested, while leaving insertion recursive so rebalancing can unwind to the root.
- Ignore duplicate values so the AVL tree remains comparable with the original set-like BST.
- Add invariant checks and tests for left-left, right-right, left-right, and right-left insertions.

Suggestions that required correction:

- Early comparison runs used too few warm-up iterations. The first measured tree runs were still JIT-warming, so the binary-tree comparison discarded 20 warm-up runs before recording medians.
- Height wording needed care. AVL height is logarithmic as a tree property; `AvlTree.Height()` itself is O(1) because the root caches the value.

Unnecessary suggestions:

- A delete operation, parent pointers, or a generic tree were unnecessary for this activity.
- Replacing the tree with a library balanced collection would have hidden the required rotations and balance-factor logic.

Development decision: keep the original unbalanced tree as the baseline and implement `AvlTree` directly, including `AvlTreeNode`, rotations, iterative search, and traversal.

## 2. Priority queue optimization, batch processing and thread safety

Useful suggestions:

- Implement the binary min-heap explicitly with sift-up, sift-down, and bottom-up heapify.
- Store a sequence number with each request so equal priorities keep arrival order. The baseline `List.Sort` path is not stable.
- Add `EnqueueRange` so a batch can be heapified once instead of sifting after every insert.
- Protect every public heap operation with one lock, and provide `TryDequeue` / `TryPeek` for concurrent consumers.
- Keep the existing `ApiRequest` model so the comparison stays about scheduling, not request shape.

Suggestions that required correction:

- `HeapPriorityQueue.Dequeue` initially produced warning CS8603 for a possible null return. The empty-queue path was corrected with an explicit null check before returning.
- The first dequeue benchmark timed setup and drain together. `StopwatchBenchmark` received a setup overload so dequeue measurements exclude the untimed fill.
- Batch enqueue of k items into a non-empty queue of size n is O(n + k), not O(k) alone, because heapify rebuilds the whole structure.

Unnecessary suggestions:

- Wrapping `PriorityQueue<TElement, TPriority>` would have been shorter, but it would not have demonstrated the heap algorithm required by the assignment.
- A concurrent heap with finer-grained locking was unnecessary. One lock is enough for the required thread safety and keeps the implementation readable.

Development decision: keep `ListBasedPriorityQueue` unchanged, implement `HeapPriorityQueue` with an internal `HeapEntry`, and measure enqueue, dequeue, total processing, and batch enqueue separately.

## 3. Sorting algorithm replacement and parallel sorting

Useful suggestions:

- Replace bubble sort with merge sort to move from O(n²) to O(n log n).
- Reuse one temporary buffer for the whole sort instead of allocating a new array at every merge.
- Keep merge sort stable by taking from the left half when values are equal.
- Add optional parallel merge sort with a threshold and a maximum degree of parallelism, and keep the two recursive halves on disjoint slices.
- Compare bubble sort, sequential merge sort, and parallel merge sort on the same cloned datasets, including duplicates, negatives, sorted input, and reverse-sorted input.

Suggestions that required correction:

- A 1,000-value sequential merge-sort measurement produced a one-run outlier. The median was retained, and the outlier was reported rather than discarded silently.
- Parallel merge sort is not automatically faster. At 500 values the parallel median was slightly slower than sequential merge sort, which matches the default threshold of 2,048.

Unnecessary suggestions:

- Parallelizing every merge, including tiny ranges, would have added scheduling cost without a measured benefit.
- Replacing the educational sort with `Array.Sort` would have skipped the required merge-sort implementation.

Development decision: keep bubble sort as the baseline, implement sequential merge sort as the main replacement, and offer parallel merge sort as a bounded optional path.

## 4. Debugging, exception handling, logging and retries

Useful suggestions:

- Identify the original defects: null tasks throw, `"Fail"` names throw, and one exception abandons the remaining queue.
- Validate names at add time and again during execution.
- Isolate each task in its own `try/catch`, continue after failure, and return success, failure, retry, and rejection counts.
- Retry only `TransientTaskException`, and only up to `MaxRetries`.
- Inject `ITaskRunner` so tests can force permanent, transient, and unexpected failures deterministically.
- Use `Microsoft.Extensions.Logging`, with `NullLogger` during benchmarks so console output is not timed.

Suggestions that required correction:

- The corrected executor had to stay sequential. Extra concurrency was unnecessary for this activity and would have changed the original execution model.
- Permanent failures and unexpected crashes must not be retried. Retrying every exception would have hidden the distinction the assignment required.
- `MaxRetries = 0` and a negative retry limit needed explicit handling and tests.

Unnecessary suggestions:

- A background worker, persistent job store, or production scheduler was outside the assignment.
- Changing the original `TaskExecutor` would have removed the baseline needed for comparison.

Development decision: leave `TaskExecutor` as the failing baseline and add `ResilientTaskExecutor` as the corrected implementation.

## 5. Performance measurement and verification

Useful suggestions:

- Use deterministic datasets, a fixed seed, discarded warm-up runs, and medians rather than a single timing.
- Compare original and optimized implementations on the same inputs.
- Report metrics that did not improve, such as shuffled AVL insertion, small-queue heap dequeue, small-array parallel sorting, and all-success resilient execution.
- Separate theoretical complexity from wall-clock milliseconds.
- Re-run Release benchmarks during final testing and update the reports from those measurements.

Suggestions that required correction:

- The consolidated performance report later contained some earlier figures that no longer matched a fresh Release run, including a 5,000-value sequential merge-sort median of 0.439 ms. Final testing re-measured the comparisons and updated the report.
- The median of 10 runs is the average of the two central ordered values. The report wording was corrected to match `BenchmarkResult`.

Unnecessary suggestions:

- Invented target timings or “expected speedups” were rejected. Only measured results were recorded.
- Additional benchmarking libraries were unnecessary because `Stopwatch` already provided a reproducible local measurement.

Development decision: keep the original baselines, measure with the existing comparison runners, and treat a better asymptotic bound as insufficient evidence unless the measured results support the claim.

## Lessons learned

LLM output was most useful when it produced a concrete implementation that could be compiled, tested, and measured. It was least useful when it suggested a library shortcut, extra architecture, or an unverified performance claim. The reliable workflow was: implement the required algorithm, test edge cases, measure both versions, and correct any suggestion that disagreed with the code or the recorded results.
