using SwiftCollab.App.Baseline;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.App.Benchmarks;

/// <summary>
/// Compares bubble sort, sequential merge sort and parallel merge sort.
/// Each timed run receives a fresh copy of the same unsorted dataset.
/// Dataset generation and result checks stay outside the stopwatch.
/// </summary>
public static class SortingComparisonRunner
{
    public static readonly int[] DefaultSizes = [500, 1_000, 2_500, 5_000, 10_000];

    public static IReadOnlyList<SortingComparisonResult> Run(BenchmarkOptions? options = null)
    {
        options ??= new BenchmarkOptions();
        var results = new List<SortingComparisonResult>();

        foreach (var size in DefaultSizes)
        {
            results.Add(Compare(
                $"{size} shuffled integers, seed {options.Seed}",
                DeterministicDatasets.CreateShuffledIntegers(size, options.Seed),
                options));
        }

        results.Add(Compare(
            $"5000 reverse-sorted integers",
            DeterministicDatasets.CreateReverseSortedIntegers(5_000),
            options));

        results.Add(Compare(
            $"5000 already-sorted integers",
            DeterministicDatasets.CreateSortedIntegers(5_000),
            options));

        results.Add(Compare(
            $"5000 integers with duplicates and negatives, seed {options.Seed}",
            DeterministicDatasets.CreateIntegersWithDuplicatesAndNegatives(5_000, options.Seed),
            options));

        return results;
    }

    public static void WriteReport(TextWriter output, IReadOnlyList<SortingComparisonResult> results, BenchmarkOptions options)
    {
        output.WriteLine("SwiftCollab sorting comparison");
        output.WriteLine($"Warm-up runs discarded: {options.WarmupRuns}");
        output.WriteLine($"Measured runs: {options.MeasuredRuns}");
        output.WriteLine($"Seed: {options.Seed}");
        output.WriteLine();

        foreach (var result in results)
        {
            output.WriteLine($"Dataset: {result.Dataset}");
            WriteTiming(output, "Bubble sort", result.BubbleSort);
            WriteTiming(output, "Sequential merge sort", result.SequentialMergeSort);
            WriteTiming(output, "Parallel merge sort", result.ParallelMergeSort);
            output.WriteLine();
        }
    }

    private static SortingComparisonResult Compare(string datasetName, int[] source, BenchmarkOptions options)
    {
        var expected = (int[])source.Clone();
        Array.Sort(expected);

        var sequential = new MergeSort();
        var parallel = new ParallelMergeSort();

        return new SortingComparisonResult
        {
            Dataset = datasetName,
            Size = source.Length,
            BubbleSort = MeasureSort(
                "Bubble sort",
                datasetName,
                source,
                expected,
                BubbleSort.Sort,
                options),
            SequentialMergeSort = MeasureSort(
                "Sequential merge sort",
                datasetName,
                source,
                expected,
                sequential.Sort,
                options),
            ParallelMergeSort = MeasureSort(
                "Parallel merge sort",
                datasetName,
                source,
                expected,
                parallel.Sort,
                options)
        };
    }

    private static BenchmarkResult MeasureSort(
        string name,
        string dataset,
        int[] source,
        int[] expected,
        Action<int[]> sort,
        BenchmarkOptions options)
    {
        for (var warmup = 0; warmup < options.WarmupRuns; warmup++)
        {
            var warmupValues = (int[])source.Clone();
            sort(warmupValues);
            VerifySorted(warmupValues, expected);
        }

        var times = new double[options.MeasuredRuns];

        for (var run = 0; run < options.MeasuredRuns; run++)
        {
            var values = (int[])source.Clone();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            sort(values);
            stopwatch.Stop();
            times[run] = stopwatch.Elapsed.TotalMilliseconds;

            VerifySorted(values, expected);
        }

        return new BenchmarkResult
        {
            Name = name,
            Dataset = dataset,
            RunTimesMilliseconds = times
        };
    }

    private static void VerifySorted(int[] values, int[] expected)
    {
        if (!values.AsSpan().SequenceEqual(expected))
        {
            throw new InvalidOperationException("A sorting implementation produced an unexpected order.");
        }
    }

    private static void WriteTiming(TextWriter output, string label, BenchmarkResult result)
    {
        output.WriteLine($"{label} median: {result.MedianMilliseconds:F3} ms");
        output.WriteLine("  runs: " + string.Join(", ", result.RunTimesMilliseconds.Select(time => time.ToString("F3"))));
    }
}
