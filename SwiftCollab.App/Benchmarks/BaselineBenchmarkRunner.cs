using SwiftCollab.App.Baseline;

namespace SwiftCollab.App.Benchmarks;

public static class BaselineBenchmarkRunner
{
    public static IReadOnlyList<BenchmarkResult> Run(BenchmarkOptions? options = null)
    {
        options ??= new BenchmarkOptions();
        var results = new List<BenchmarkResult>();

        var shuffledTreeValues = DeterministicDatasets.CreateShuffledIntegers(options.BinarySearchTreeSize, options.Seed);
        var sortedTreeValues = DeterministicDatasets.CreateSortedIntegers(options.BinarySearchTreeSize);
        var reverseSortValues = DeterministicDatasets.CreateReverseSortedIntegers(options.BubbleSortSize);
        var shuffledSortValues = DeterministicDatasets.CreateShuffledIntegers(options.BubbleSortSize, options.Seed);
        var apiRequests = DeterministicDatasets.CreateApiRequests(options.PriorityQueueSize, options.Seed);
        var tasks = DeterministicDatasets.CreateSuccessfulTasks(options.TaskCount);

        results.Add(StopwatchBenchmark.Measure(
            "Unbalanced BST insert and search",
            $"{options.BinarySearchTreeSize} shuffled unique integers, seed {options.Seed}",
            () => InsertAndSearch(shuffledTreeValues),
            options));

        results.Add(StopwatchBenchmark.Measure(
            "Unbalanced BST insert and search",
            $"{options.BinarySearchTreeSize} already-sorted integers (degenerate tree)",
            () => InsertAndSearch(sortedTreeValues),
            options));

        results.Add(StopwatchBenchmark.Measure(
            "List-based priority queue enqueue and dequeue",
            $"{options.PriorityQueueSize} API requests, priorities 1-10, seed {options.Seed}",
            () => EnqueueAndDequeue(apiRequests),
            options));

        results.Add(StopwatchBenchmark.Measure(
            "Bubble sort",
            $"{options.BubbleSortSize} reverse-sorted integers",
            () => SortCopy(reverseSortValues),
            options));

        results.Add(StopwatchBenchmark.Measure(
            "Bubble sort",
            $"{options.BubbleSortSize} shuffled integers, seed {options.Seed}",
            () => SortCopy(shuffledSortValues),
            options));

        results.Add(StopwatchBenchmark.Measure(
            "Sequential TaskExecutor",
            $"{options.TaskCount} successful task names",
            () => ExecuteTasks(tasks),
            options));

        return results;
    }

    public static void WriteReport(TextWriter output, IReadOnlyList<BenchmarkResult> results, BenchmarkOptions options)
    {
        output.WriteLine("SwiftCollab baseline benchmarks");
        output.WriteLine($"Warm-up runs discarded: {options.WarmupRuns}");
        output.WriteLine($"Measured runs: {options.MeasuredRuns}");
        output.WriteLine($"Seed: {options.Seed}");
        output.WriteLine();

        foreach (var result in results)
        {
            output.WriteLine(result.Name);
            output.WriteLine($"Dataset: {result.Dataset}");
            output.WriteLine("Run times (ms): " + string.Join(", ", result.RunTimesMilliseconds.Select(time => time.ToString("F3"))));
            output.WriteLine($"Min: {result.MinimumMilliseconds:F3} ms");
            output.WriteLine($"Max: {result.MaximumMilliseconds:F3} ms");
            output.WriteLine($"Average: {result.AverageMilliseconds:F3} ms");
            output.WriteLine($"Median: {result.MedianMilliseconds:F3} ms");
            output.WriteLine();
        }
    }

    private static void InsertAndSearch(int[] values)
    {
        var tree = new UnbalancedBinarySearchTree();

        foreach (var value in values)
        {
            tree.Insert(value);
        }

        foreach (var value in values)
        {
            if (!tree.Search(value))
            {
                throw new InvalidOperationException($"Baseline BST search missed {value}.");
            }
        }

        _ = tree.InOrderTraversal();
    }

    private static void EnqueueAndDequeue(ApiRequest[] requests)
    {
        var queue = new ListBasedPriorityQueue();

        foreach (var request in requests)
        {
            queue.Enqueue(request);
        }

        var previousPriority = int.MinValue;
        while (!queue.IsEmpty)
        {
            var next = queue.Dequeue();
            if (next.Priority < previousPriority)
            {
                throw new InvalidOperationException("Baseline priority queue dequeued out of order.");
            }

            previousPriority = next.Priority;
        }
    }

    private static void SortCopy(int[] values)
    {
        var copy = (int[])values.Clone();
        BubbleSort.Sort(copy);

        for (var index = 1; index < copy.Length; index++)
        {
            if (copy[index - 1] > copy[index])
            {
                throw new InvalidOperationException("Baseline bubble sort produced unsorted output.");
            }
        }
    }

    private static void ExecuteTasks(string?[] tasks)
    {
        var executor = new TaskExecutor();

        foreach (var task in tasks)
        {
            executor.Enqueue(task);
        }

        executor.ExecuteAll();

        if (executor.ExecutedTasks.Count != tasks.Length)
        {
            throw new InvalidOperationException("Baseline task executor did not complete every successful task.");
        }
    }
}
