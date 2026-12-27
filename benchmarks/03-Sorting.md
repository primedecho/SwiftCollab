# Sorting optimization measurements

These figures are **actual measured results**. They compare the original bubble sort with sequential merge sort and parallel merge sort. They are not proposed targets.

Design notes are in [`docs/04-Sorting-Optimization.md`](../docs/04-Sorting-Optimization.md).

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
| Command | `dotnet run --project SwiftCollab.App -c Release -- --compare-sorting` |
| Timing method | `Stopwatch` around the sort call only |
| Warm-up runs discarded | 8 |
| Measured runs | 10 |
| Seed | `20261227` |
| Parallel threshold | 2,048 |
| Parallel degree | Processor count |
| Dataset handling | Each algorithm received a fresh copy of the same unsorted array |

Data generation, array cloning, and the post-sort correctness check were excluded from the measured sorting time. The median of 10 runs is the average of the two central ordered values.

## Complexity

| Algorithm | Time complexity | Auxiliary memory |
| --- | --- | --- |
| Bubble sort | O(n²) in the best, average, and worst cases | O(1) |
| Sequential merge sort | O(n log n) in the best, average, and worst cases | O(n) reusable buffer |
| Parallel merge sort | O(n log n) work; concurrent halves when the range is large enough | O(n) shared buffer |

## Increasing shuffled datasets

| Size | Bubble sort median (ms) | Sequential merge sort median (ms) | Parallel merge sort median (ms) |
| --- | --- | --- | --- |
| 500 | 0.133 | 0.046 | 0.048 |
| 1,000 | 0.411 | 0.091 | 0.089 |
| 2,500 | 2.228 | 0.229 | 0.138 |
| 5,000 | 8.498 | 0.240 | 0.145 |
| 10,000 | 36.399 | 0.515 | 0.250 |

Bubble-sort time grew much faster than merge-sort time as the dataset size increased. At 500 and 1,000 values, both sizes are below the parallel threshold of 2,048, so parallel merge sort stayed sequential. From 2,500 values upward, parallel merge sort was faster than sequential merge sort on this machine. The 1,000-value sequential merge-sort run included one outlier of 0.831 ms; the median remained 0.091 ms.

### 500 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 0.127 | 0.142 | 0.132 | 0.133 |
| Sequential merge sort | 0.045 | 0.065 | 0.049 | 0.046 |
| Parallel merge sort | 0.045 | 0.050 | 0.048 | 0.048 |

Bubble sort runs (ms): 0.142, 0.133, 0.133, 0.135, 0.130, 0.133, 0.130, 0.127, 0.133, 0.128

Sequential merge sort runs (ms): 0.052, 0.046, 0.047, 0.045, 0.045, 0.046, 0.046, 0.065, 0.051, 0.046

Parallel merge sort runs (ms): 0.050, 0.049, 0.049, 0.046, 0.048, 0.047, 0.050, 0.048, 0.046, 0.045

### 1,000 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 0.399 | 0.422 | 0.411 | 0.411 |
| Sequential merge sort | 0.084 | 0.831 | 0.164 | 0.091 |
| Parallel merge sort | 0.085 | 0.093 | 0.089 | 0.089 |

Bubble sort runs (ms): 0.422, 0.415, 0.410, 0.413, 0.420, 0.405, 0.405, 0.405, 0.412, 0.399

Sequential merge sort runs (ms): 0.091, 0.831, 0.097, 0.094, 0.091, 0.092, 0.087, 0.085, 0.084, 0.086

Parallel merge sort runs (ms): 0.090, 0.089, 0.092, 0.085, 0.090, 0.089, 0.093, 0.087, 0.088, 0.086

### 2,500 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 2.203 | 2.297 | 2.232 | 2.228 |
| Sequential merge sort | 0.219 | 0.233 | 0.228 | 0.229 |
| Parallel merge sort | 0.131 | 0.260 | 0.152 | 0.138 |

Bubble sort runs (ms): 2.231, 2.297, 2.206, 2.235, 2.229, 2.203, 2.226, 2.255, 2.221, 2.212

Sequential merge sort runs (ms): 0.233, 0.233, 0.228, 0.229, 0.231, 0.227, 0.219, 0.227, 0.233, 0.224

Parallel merge sort runs (ms): 0.147, 0.141, 0.138, 0.137, 0.138, 0.135, 0.132, 0.131, 0.260, 0.156

### 5,000 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 8.436 | 8.895 | 8.531 | 8.498 |
| Sequential merge sort | 0.230 | 0.248 | 0.240 | 0.240 |
| Parallel merge sort | 0.141 | 0.160 | 0.147 | 0.145 |

Bubble sort runs (ms): 8.436, 8.549, 8.452, 8.484, 8.512, 8.536, 8.449, 8.498, 8.498, 8.895

Sequential merge sort runs (ms): 0.248, 0.246, 0.242, 0.247, 0.240, 0.235, 0.240, 0.238, 0.238, 0.230

Parallel merge sort runs (ms): 0.160, 0.154, 0.151, 0.149, 0.146, 0.144, 0.144, 0.144, 0.141, 0.141

### 10,000 shuffled integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 35.399 | 36.915 | 36.253 | 36.399 |
| Sequential merge sort | 0.508 | 0.678 | 0.532 | 0.515 |
| Parallel merge sort | 0.226 | 0.445 | 0.279 | 0.250 |

Bubble sort runs (ms): 36.427, 35.399, 35.845, 36.371, 36.738, 36.915, 36.491, 35.648, 36.117, 36.578

Sequential merge sort runs (ms): 0.517, 0.512, 0.517, 0.509, 0.678, 0.517, 0.512, 0.538, 0.508, 0.513

Parallel merge sort runs (ms): 0.445, 0.226, 0.278, 0.252, 0.264, 0.248, 0.351, 0.243, 0.243, 0.239

## Additional 5,000-value datasets

| Dataset | Bubble sort median (ms) | Sequential merge sort median (ms) | Parallel merge sort median (ms) |
| --- | --- | --- | --- |
| Reverse-sorted integers | 12.989 | 0.058 | 0.051 |
| Already sorted integers | 5.527 | 0.058 | 0.039 |
| Duplicates and negatives, seed `20261227` | 8.605 | 0.239 | 0.131 |

Bubble sort remained quadratic on already sorted input. Merge sort was especially fast on sorted and reverse-sorted input because those merges take a simple leftover-copy path after one side is exhausted. The duplicates-and-negatives dataset behaved like the shuffled dataset.

### 5,000 reverse-sorted integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 12.855 | 13.391 | 13.010 | 12.989 |
| Sequential merge sort | 0.057 | 0.060 | 0.058 | 0.058 |
| Parallel merge sort | 0.028 | 0.059 | 0.049 | 0.051 |

Bubble sort runs (ms): 12.956, 12.930, 12.910, 13.006, 13.062, 13.014, 12.988, 12.855, 13.391, 12.991

Sequential merge sort runs (ms): 0.060, 0.059, 0.058, 0.057, 0.058, 0.057, 0.057, 0.057, 0.059, 0.058

Parallel merge sort runs (ms): 0.058, 0.049, 0.058, 0.055, 0.053, 0.059, 0.040, 0.028, 0.043, 0.043

### 5,000 already sorted integers

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 5.442 | 5.967 | 5.644 | 5.527 |
| Sequential merge sort | 0.057 | 0.070 | 0.059 | 0.058 |
| Parallel merge sort | 0.036 | 0.046 | 0.040 | 0.039 |

Bubble sort runs (ms): 5.534, 5.508, 5.442, 5.948, 5.967, 5.520, 5.934, 5.573, 5.520, 5.493

Sequential merge sort runs (ms): 0.059, 0.057, 0.057, 0.057, 0.059, 0.070, 0.058, 0.057, 0.058, 0.057

Parallel merge sort runs (ms): 0.046, 0.042, 0.038, 0.037, 0.044, 0.041, 0.036, 0.040, 0.037, 0.037

### 5,000 integers with duplicates and negatives

| Algorithm | Min | Max | Average | Median |
| --- | --- | --- | --- | --- |
| Bubble sort | 8.545 | 8.735 | 8.612 | 8.605 |
| Sequential merge sort | 0.233 | 0.307 | 0.248 | 0.239 |
| Parallel merge sort | 0.128 | 0.164 | 0.138 | 0.131 |

Bubble sort runs (ms): 8.735, 8.545, 8.556, 8.558, 8.638, 8.675, 8.639, 8.650, 8.572, 8.556

Sequential merge sort runs (ms): 0.247, 0.252, 0.307, 0.246, 0.239, 0.238, 0.238, 0.239, 0.239, 0.233

Parallel merge sort runs (ms): 0.131, 0.131, 0.140, 0.129, 0.131, 0.128, 0.128, 0.164, 0.152, 0.149

## Summary

Merge sort replaced quadratic bubble sort with O(n log n) sorting and a reusable O(n) buffer. Sequential merge sort was already much faster than bubble sort at every measured size. Parallel merge sort helped once the dataset exceeded the 2,048 threshold, and it offered no useful gain on the smaller arrays that stayed sequential.
