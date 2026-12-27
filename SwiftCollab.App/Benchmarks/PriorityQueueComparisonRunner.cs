using SwiftCollab.App.Baseline;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.App.Benchmarks;

/// <summary>
/// Compares the original List.Sort priority queue with the binary min-heap
/// on identical API request datasets.
/// </summary>
public static class PriorityQueueComparisonRunner
{
    public static IReadOnlyList<PriorityQueueComparisonResult> Run(BenchmarkOptions? options = null)
    {
        options ??= new BenchmarkOptions();
        var requests = DeterministicDatasets.CreateApiRequests(options.PriorityQueueSize, options.Seed);
        var largeRequests = DeterministicDatasets.CreateApiRequests(options.PriorityQueueSize * 4, options.Seed);

        return
        [
            Compare($"{options.PriorityQueueSize} API requests, priorities 1-10, seed {options.Seed}", requests, options),
            Compare($"{largeRequests.Length} API requests, priorities 1-10, seed {options.Seed}", largeRequests, options)
        ];
    }

    public static void WriteReport(TextWriter output, IReadOnlyList<PriorityQueueComparisonResult> results, BenchmarkOptions options)
    {
        output.WriteLine("SwiftCollab priority queue comparison");
        output.WriteLine($"Warm-up runs discarded: {options.WarmupRuns}");
        output.WriteLine($"Measured runs: {options.MeasuredRuns}");
        output.WriteLine($"Seed: {options.Seed}");
        output.WriteLine();

        foreach (var result in results)
        {
            output.WriteLine($"Dataset: {result.Dataset}");
            WriteTiming(output, "Baseline enqueue", result.BaselineEnqueue);
            WriteTiming(output, "Heap enqueue", result.OptimizedEnqueue);
            WriteTiming(output, "Baseline dequeue", result.BaselineDequeue);
            WriteTiming(output, "Heap dequeue", result.OptimizedDequeue);
            WriteTiming(output, "Baseline total", result.BaselineTotal);
            WriteTiming(output, "Heap total", result.OptimizedTotal);
            WriteTiming(output, "Heap batch enqueue", result.OptimizedBatchEnqueue);
            output.WriteLine();
        }
    }

    private static PriorityQueueComparisonResult Compare(string datasetName, ApiRequest[] requests, BenchmarkOptions options)
    {
        return new PriorityQueueComparisonResult
        {
            Dataset = datasetName,
            Size = requests.Length,
            BaselineEnqueue = StopwatchBenchmark.Measure(
                "List-based enqueue",
                datasetName,
                () => BuildBaseline(requests),
                options),
            OptimizedEnqueue = StopwatchBenchmark.Measure(
                "Heap enqueue",
                datasetName,
                () => BuildHeap(requests),
                options),
            BaselineDequeue = StopwatchBenchmark.Measure(
                "List-based dequeue",
                datasetName,
                () => BuildBaseline(requests),
                DrainBaseline,
                options),
            OptimizedDequeue = StopwatchBenchmark.Measure(
                "Heap dequeue",
                datasetName,
                () => BuildHeap(requests),
                DrainHeap,
                options),
            BaselineTotal = StopwatchBenchmark.Measure(
                "List-based total",
                datasetName,
                () => DrainBaseline(BuildBaseline(requests)),
                options),
            OptimizedTotal = StopwatchBenchmark.Measure(
                "Heap total",
                datasetName,
                () => DrainHeap(BuildHeap(requests)),
                options),
            OptimizedBatchEnqueue = StopwatchBenchmark.Measure(
                "Heap batch enqueue",
                datasetName,
                () => BuildHeapBatch(requests),
                options)
        };
    }

    private static ListBasedPriorityQueue BuildBaseline(ApiRequest[] requests)
    {
        var queue = new ListBasedPriorityQueue();
        foreach (var request in requests)
        {
            queue.Enqueue(request);
        }

        return queue;
    }

    private static HeapPriorityQueue BuildHeap(ApiRequest[] requests)
    {
        var queue = new HeapPriorityQueue();
        foreach (var request in requests)
        {
            queue.Enqueue(request);
        }

        if (!queue.SatisfiesHeapInvariants())
        {
            throw new InvalidOperationException("Heap invariants failed after enqueue.");
        }

        return queue;
    }

    private static HeapPriorityQueue BuildHeapBatch(ApiRequest[] requests)
    {
        var queue = new HeapPriorityQueue();
        queue.EnqueueRange(requests);

        if (!queue.SatisfiesHeapInvariants())
        {
            throw new InvalidOperationException("Heap invariants failed after batch enqueue.");
        }

        return queue;
    }

    private static void DrainBaseline(ListBasedPriorityQueue queue)
    {
        var previous = int.MinValue;
        while (!queue.IsEmpty)
        {
            var next = queue.Dequeue();
            if (next.Priority < previous)
            {
                throw new InvalidOperationException("Baseline priority queue dequeued out of order.");
            }

            previous = next.Priority;
        }
    }

    private static void DrainHeap(HeapPriorityQueue queue)
    {
        var previousPriority = int.MinValue;
        while (queue.TryDequeue(out var next))
        {
            if (next!.Priority < previousPriority)
            {
                throw new InvalidOperationException("Heap priority queue dequeued out of order.");
            }

            previousPriority = next.Priority;
        }
    }

    private static void WriteTiming(TextWriter output, string label, BenchmarkResult result)
    {
        output.WriteLine($"{label} median: {result.MedianMilliseconds:F3} ms");
        output.WriteLine("  runs: " + string.Join(", ", result.RunTimesMilliseconds.Select(time => time.ToString("F3"))));
    }
}
