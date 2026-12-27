# Baseline performance measurements

These figures are **actual measured results** for the original SwiftCollab baselines. They are not proposed targets. No optimized binary tree, heap-based priority queue, faster sort, or resilient task executor was used.

Algorithm descriptions, expected complexity, and known limitations are in [`docs/01-Baseline.md`](../docs/01-Baseline.md).

## Testing conditions

| Condition | Value |
| --- | --- |
| Date | 27 December 2026 |
| Operating system | Windows 10.0.26300 |
| Processor | 13th Gen Intel Core i7-13700F, 16 cores, 24 logical processors |
| Memory | 32 GB |
| .NET SDK | 10.0.405 |
| Target framework | net10.0 |
| Configuration | Release |
| Command | `dotnet run --project SwiftCollab.App -c Release -- --measure-baseline` |
| Timing method | `Stopwatch` around each complete baseline operation |
| Warm-up runs discarded | 8 |
| Measured runs | 10 |
| Seed | `20261227` |
| Cache state | Warm process after discarded warm-up runs |
| Algorithm optimization | None |

Each measured run rebuilt or copied the deterministic dataset as needed, executed the original baseline, and checked the result. Times below are wall-clock milliseconds in execution order. The median of 10 runs is the average of the two central ordered values.

## Datasets

| Baseline | Dataset |
| --- | --- |
| Unbalanced BST, mixed input | 2,000 shuffled unique integers `1..2000`, seed `20261227`. Insert every value, search every value, then run in-order traversal. |
| Unbalanced BST, sorted input | 2,000 already-sorted integers `1..2000`. This produces a degenerate tree of height 2,000. |
| List-based priority queue | 1,500 `ApiRequest` values with endpoints `/api/resource/n` and priorities `1..10`, seed `20261227`. Enqueue every request, then dequeue the full queue. |
| Bubble sort, reverse input | 2,500 reverse-sorted integers. Each run sorts a fresh copy. |
| Bubble sort, shuffled input | 2,500 shuffled integers, seed `20261227`. Each run sorts a fresh copy. |
| Sequential TaskExecutor | 20,000 successful task names `Process-00001` … `Process-20000`. |

## Measured execution times

### Unbalanced BST, shuffled input

| Run | Time (ms) |
| --- | --- |
| 1 | 0.440 |
| 2 | 0.400 |
| 3 | 0.369 |
| 4 | 0.362 |
| 5 | 0.358 |
| 6 | 0.356 |
| 7 | 0.358 |
| 8 | 0.366 |
| 9 | 0.394 |
| 10 | 0.369 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.356 |
| Maximum | 0.440 |
| Average | 0.377 |
| Median | 0.367 |
### Unbalanced BST, already-sorted input

| Run | Time (ms) |
| --- | --- |
| 1 | 20.211 |
| 2 | 10.994 |
| 3 | 6.770 |
| 4 | 8.869 |
| 5 | 6.560 |
| 6 | 6.597 |
| 7 | 6.662 |
| 8 | 7.174 |
| 9 | 6.890 |
| 10 | 7.468 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 6.560 |
| Maximum | 20.211 |
| Average | 8.819 |
| Median | 7.032 |

The sorted-input tree remains far slower than the shuffled-input tree, which matches the drop from roughly logarithmic height to linear height.

### List-based priority queue

| Run | Time (ms) |
| --- | --- |
| 1 | 15.248 |
| 2 | 16.185 |
| 3 | 15.154 |
| 4 | 15.351 |
| 5 | 15.318 |
| 6 | 15.131 |
| 7 | 15.301 |
| 8 | 15.316 |
| 9 | 15.079 |
| 10 | 15.220 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 15.079 |
| Maximum | 16.185 |
| Average | 15.330 |
| Median | 15.275 |
### Bubble sort, reverse-sorted input

| Run | Time (ms) |
| --- | --- |
| 1 | 3.353 |
| 2 | 3.191 |
| 3 | 3.249 |
| 4 | 3.372 |
| 5 | 3.257 |
| 6 | 3.237 |
| 7 | 3.362 |
| 8 | 3.374 |
| 9 | 3.195 |
| 10 | 3.405 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 3.191 |
| Maximum | 3.405 |
| Average | 3.299 |
| Median | 3.305 |
### Bubble sort, shuffled input

| Run | Time (ms) |
| --- | --- |
| 1 | 2.246 |
| 2 | 2.256 |
| 3 | 2.581 |
| 4 | 2.254 |
| 5 | 2.434 |
| 6 | 2.321 |
| 7 | 2.239 |
| 8 | 2.555 |
| 9 | 2.253 |
| 10 | 2.428 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 2.239 |
| Maximum | 2.581 |
| Average | 2.357 |
| Median | 2.288 |
### Sequential TaskExecutor

| Run | Time (ms) |
| --- | --- |
| 1 | 0.234 |
| 2 | 0.357 |
| 3 | 0.236 |
| 4 | 0.235 |
| 5 | 0.234 |
| 6 | 0.227 |
| 7 | 0.235 |
| 8 | 0.301 |
| 9 | 0.234 |
| 10 | 0.232 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.227 |
| Maximum | 0.357 |
| Average | 0.253 |
| Median | 0.234 |
## Summary

| Baseline | Median (ms) |
| --- | --- |
| Unbalanced BST insert and search, shuffled 2,000 values | 0.367 |
| Unbalanced BST insert and search, sorted 2,000 values | 7.032 |
| List-based priority queue, 1,500 requests | 15.275 |
| Bubble sort, 2,500 reverse-sorted values | 3.305 |
| Bubble sort, 2,500 shuffled values | 2.288 |
| Sequential TaskExecutor, 20,000 successful tasks | 0.234 |

Later optimized stages can repeat the same datasets, seed, warm-up count, and measured-run count, then compare medians against this table.
