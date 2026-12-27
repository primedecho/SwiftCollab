# Binary tree optimization measurements

These figures are **actual measured results**. They compare the original unbalanced binary search tree with the self-balancing AVL tree on identical datasets. They are not proposed targets.

Design notes are in [`docs/02-Binary-Tree.md`](../docs/02-Binary-Tree.md). The earlier baseline-only timings are in [`benchmarks/01-Baseline.md`](01-Baseline.md).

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
| Command | `dotnet run --project SwiftCollab.App -c Release -- --compare-binary-tree` |
| Timing method | `Stopwatch` around insertion or search only |
| Warm-up runs discarded | 20 |
| Measured runs | 10 |
| Seed | `20261227` |
| Tree size | 2,000 unique integers |
| Duplicate policy | Ignore duplicates on both trees |

Insertion measurements rebuild a fresh tree from the dataset. Search measurements reuse one tree built before timing. Each search run looks up every inserted value and every corresponding missing value `-n`. The median of 10 runs is the average of the two central ordered values.

## Theoretical complexity

| Operation | Unbalanced BST | AVL tree |
| --- | --- | --- |
| Insert, mixed input | O(log n) average | O(log n) |
| Insert, sorted or reverse-sorted input | O(n) | O(log n) |
| Search, mixed input | O(log n) average | O(log n) |
| Search, sorted or reverse-sorted input | O(n) | O(log n) |
| Height after n insertions | Up to n | O(log n), at most about 1.44 log2(n) |

For `n = 2000`, a balanced AVL height is expected to be near 11 to 14. A degenerate unbalanced tree has height 2000.

## Tree height

| Dataset | Unbalanced BST height | AVL height |
| --- | --- | --- |
| Shuffled unique integers, seed `20261227` | 23 | 13 |
| Already-sorted integers `1..2000` | 2000 | 11 |
| Reverse-sorted integers `2000..1` | 2000 | 11 |

The shuffled baseline tree happened to stay reasonably short on this seed. The sorted and reverse-sorted datasets expose the original degeneration. The AVL tree stayed near the theoretical logarithmic height on every dataset.

## Shuffled unique integers

### Baseline insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 0.224 |
| 2 | 0.236 |
| 3 | 0.198 |
| 4 | 0.204 |
| 5 | 0.202 |
| 6 | 0.208 |
| 7 | 0.187 |
| 8 | 0.189 |
| 9 | 0.202 |
| 10 | 0.187 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.187 |
| Maximum | 0.236 |
| Average | 0.204 |
| Median | 0.202 |

### AVL insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 0.554 |
| 2 | 0.546 |
| 3 | 0.555 |
| 4 | 0.566 |
| 5 | 0.589 |
| 6 | 0.606 |
| 7 | 0.556 |
| 8 | 0.546 |
| 9 | 0.562 |
| 10 | 0.573 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.546 |
| Maximum | 0.606 |
| Average | 0.565 |
| Median | 0.559 |

On this already mixed dataset, AVL insertion was slower than the unbalanced tree. The extra work is height maintenance and occasional rotations. Search still favored the AVL tree because its height was 13 rather than 23, and because lookup is iterative.

### Baseline search

| Run | Time (ms) |
| --- | --- |
| 1 | 0.231 |
| 2 | 0.233 |
| 3 | 0.231 |
| 4 | 0.239 |
| 5 | 0.233 |
| 6 | 0.292 |
| 7 | 0.231 |
| 8 | 0.238 |
| 9 | 0.236 |
| 10 | 0.233 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.231 |
| Maximum | 0.292 |
| Average | 0.240 |
| Median | 0.233 |

### AVL search

| Run | Time (ms) |
| --- | --- |
| 1 | 0.130 |
| 2 | 0.183 |
| 3 | 0.137 |
| 4 | 0.137 |
| 5 | 0.134 |
| 6 | 0.136 |
| 7 | 0.141 |
| 8 | 0.136 |
| 9 | 0.134 |
| 10 | 0.135 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.130 |
| Maximum | 0.183 |
| Average | 0.140 |
| Median | 0.136 |

## Already-sorted integers

### Baseline insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 5.080 |
| 2 | 4.722 |
| 3 | 4.651 |
| 4 | 4.496 |
| 5 | 4.679 |
| 6 | 4.612 |
| 7 | 4.470 |
| 8 | 4.812 |
| 9 | 4.705 |
| 10 | 4.644 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 4.470 |
| Maximum | 5.080 |
| Average | 4.687 |
| Median | 4.665 |

### AVL insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 0.079 |
| 2 | 0.076 |
| 3 | 0.074 |
| 4 | 0.080 |
| 5 | 0.080 |
| 6 | 0.088 |
| 7 | 0.076 |
| 8 | 0.081 |
| 9 | 0.080 |
| 10 | 0.079 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.074 |
| Maximum | 0.088 |
| Average | 0.079 |
| Median | 0.079 |

### Baseline search

| Run | Time (ms) |
| --- | --- |
| 1 | 2.004 |
| 2 | 2.178 |
| 3 | 2.014 |
| 4 | 2.003 |
| 5 | 2.162 |
| 6 | 2.075 |
| 7 | 2.000 |
| 8 | 2.181 |
| 9 | 2.125 |
| 10 | 2.011 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 2.000 |
| Maximum | 2.181 |
| Average | 2.075 |
| Median | 2.045 |

### AVL search

| Run | Time (ms) |
| --- | --- |
| 1 | 0.057 |
| 2 | 0.075 |
| 3 | 0.067 |
| 4 | 0.062 |
| 5 | 0.064 |
| 6 | 0.062 |
| 7 | 0.063 |
| 8 | 0.063 |
| 9 | 0.063 |
| 10 | 0.064 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.057 |
| Maximum | 0.075 |
| Average | 0.064 |
| Median | 0.063 |

Sorted insertion made the baseline tree a 2,000-node chain. AVL insertion stayed logarithmic and was much faster on the median. AVL search was also much faster than baseline search.

## Reverse-sorted integers

### Baseline insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 7.360 |
| 2 | 7.140 |
| 3 | 7.166 |
| 4 | 7.703 |
| 5 | 7.193 |
| 6 | 7.189 |
| 7 | 7.763 |
| 8 | 8.544 |
| 9 | 7.839 |
| 10 | 7.825 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 7.140 |
| Maximum | 8.544 |
| Average | 7.572 |
| Median | 7.532 |

### AVL insertion

| Run | Time (ms) |
| --- | --- |
| 1 | 0.085 |
| 2 | 0.082 |
| 3 | 0.077 |
| 4 | 0.077 |
| 5 | 0.084 |
| 6 | 0.074 |
| 7 | 0.076 |
| 8 | 0.078 |
| 9 | 0.078 |
| 10 | 0.081 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.074 |
| Maximum | 0.085 |
| Average | 0.079 |
| Median | 0.078 |

### Baseline search

| Run | Time (ms) |
| --- | --- |
| 1 | 7.007 |
| 2 | 6.100 |
| 3 | 6.048 |
| 4 | 6.033 |
| 5 | 6.024 |
| 6 | 6.006 |
| 7 | 6.105 |
| 8 | 6.032 |
| 9 | 6.046 |
| 10 | 6.014 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 6.006 |
| Maximum | 7.007 |
| Average | 6.141 |
| Median | 6.040 |

### AVL search

| Run | Time (ms) |
| --- | --- |
| 1 | 0.062 |
| 2 | 0.063 |
| 3 | 0.066 |
| 4 | 0.062 |
| 5 | 0.062 |
| 6 | 0.062 |
| 7 | 0.060 |
| 8 | 0.060 |
| 9 | 0.059 |
| 10 | 0.063 |

| Statistic | Time (ms) |
| --- | --- |
| Minimum | 0.059 |
| Maximum | 0.066 |
| Average | 0.062 |
| Median | 0.062 |

Reverse-sorted input produced the same AVL height as sorted input. Baseline search was slower on the reverse-sorted chain than on the sorted chain, which is consistent with recursive lookup of a left-leaning degenerate tree.

## Median comparison

| Dataset | Metric | Unbalanced BST | AVL tree |
| --- | --- | --- | --- |
| Shuffled | Insertion median (ms) | 0.202 | 0.559 |
| Shuffled | Search median (ms) | 0.233 | 0.136 |
| Shuffled | Height | 23 | 13 |
| Sorted | Insertion median (ms) | 4.665 | 0.079 |
| Sorted | Search median (ms) | 2.045 | 0.063 |
| Sorted | Height | 2000 | 11 |
| Reverse-sorted | Insertion median (ms) | 7.532 | 0.078 |
| Reverse-sorted | Search median (ms) | 6.040 | 0.062 |
| Reverse-sorted | Height | 2000 | 11 |

The AVL tree does not win every mixed-input insertion measurement, because balancing has a cost when the baseline tree is already short. It does keep height logarithmic for every insertion order, and that is the optimization Activity 1 required.
