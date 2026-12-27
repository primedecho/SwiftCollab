using Microsoft.Extensions.Logging.Abstractions;
using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.App;

/// <summary>
/// Interactive console menu for the completed SwiftCollab application.
/// Demonstrations call the optimized implementations directly.
/// Invalid input is rejected and the menu is shown again.
/// </summary>
public sealed class ConsoleMenu
{
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly bool _useFullBenchmarks;

    public ConsoleMenu(TextReader input, TextWriter output, bool useFullBenchmarks = true)
    {
        _input = input;
        _output = output;
        _useFullBenchmarks = useFullBenchmarks;
    }

    public void Run()
    {
        while (true)
        {
            WriteMenu();
            _output.Write("Select an option: ");
            var choice = _input.ReadLine();

            if (choice is null)
            {
                _output.WriteLine();
                _output.WriteLine("No more input. Exiting.");
                return;
            }

            switch (choice.Trim())
            {
                case "1":
                    DemonstrateAvlTree();
                    break;
                case "2":
                    DemonstratePriorityQueue();
                    break;
                case "3":
                    DemonstrateSorting();
                    break;
                case "4":
                    DemonstrateTaskExecution();
                    break;
                case "5":
                    RunPerformanceComparisons();
                    break;
                case "6":
                    _output.WriteLine("Exiting SwiftCollab.");
                    return;
                default:
                    _output.WriteLine("Invalid option. Enter a number from 1 to 6.");
                    _output.WriteLine();
                    break;
            }
        }
    }

    private void WriteMenu()
    {
        _output.WriteLine("SwiftCollab");
        _output.WriteLine("1. Demonstrate the optimized AVL tree");
        _output.WriteLine("2. Demonstrate the optimized priority queue");
        _output.WriteLine("3. Demonstrate the sorting algorithms");
        _output.WriteLine("4. Demonstrate resilient task execution");
        _output.WriteLine("5. Run performance comparisons");
        _output.WriteLine("6. Exit");
        _output.WriteLine();
    }

    private void DemonstrateAvlTree()
    {
        _output.WriteLine();
        _output.WriteLine("Optimized AVL tree");

        var tree = new AvlTree();
        foreach (var value in new[] { 8, 3, 10, 1, 6, 14, 4, 7, 13 })
        {
            tree.Insert(value);
        }

        _output.WriteLine("Inserted: 8, 3, 10, 1, 6, 14, 4, 7, 13");
        _output.WriteLine("In-order traversal: " + string.Join(", ", tree.InOrderTraversal()));
        _output.WriteLine($"Search 6: {tree.Search(6)}");
        _output.WriteLine($"Search 9: {tree.Search(9)}");
        _output.WriteLine($"Height after mixed inserts: {tree.Height()}");
        _output.WriteLine($"AVL invariants hold: {tree.SatisfiesAvlInvariants()}");

        var sortedTree = new AvlTree();
        foreach (var value in DeterministicDatasets.CreateSortedIntegers(15))
        {
            sortedTree.Insert(value);
        }

        _output.WriteLine("In-order traversal after inserting 1..15: " + string.Join(", ", sortedTree.InOrderTraversal()));
        _output.WriteLine($"Height after sorted inserts: {sortedTree.Height()}");
        _output.WriteLine($"Search 15: {sortedTree.Search(15)}");
        _output.WriteLine($"Search 16: {sortedTree.Search(16)}");
        _output.WriteLine();
    }

    private void DemonstratePriorityQueue()
    {
        _output.WriteLine();
        _output.WriteLine("Optimized API request priority queue");

        var queue = new HeapPriorityQueue();
        queue.Enqueue(new ApiRequest("/api/reports", 5));
        queue.Enqueue(new ApiRequest("/api/health", 1));
        queue.EnqueueRange(
        [
            new ApiRequest("/api/users", 3),
            new ApiRequest("/api/audit", 1),
            new ApiRequest("/api/metrics", 3)
        ]);

        _output.WriteLine($"Queued requests: {queue.Count}");
        _output.WriteLine("Next request: " + queue.Peek());
        _output.WriteLine("Processing order:");

        while (queue.TryDequeue(out var request))
        {
            _output.WriteLine("  " + request);
        }

        _output.WriteLine("Empty queue dequeue succeeded: " + queue.TryDequeue(out _));
        _output.WriteLine();
    }

    private void DemonstrateSorting()
    {
        _output.WriteLine();
        _output.WriteLine("Sorting algorithms");

        var original = DeterministicDatasets.CreateShuffledIntegers(10);
        var bubble = (int[])original.Clone();
        var sequential = (int[])original.Clone();
        var parallel = (int[])original.Clone();

        BubbleSort.Sort(bubble);
        new MergeSort().Sort(sequential);
        new ParallelMergeSort(new ParallelMergeSortOptions { ParallelThreshold = 4, MaxDegreeOfParallelism = 4 }).Sort(parallel);

        _output.WriteLine("Original dataset: " + string.Join(", ", original));
        _output.WriteLine("Bubble sort:      " + string.Join(", ", bubble));
        _output.WriteLine("Merge sort:       " + string.Join(", ", sequential));
        _output.WriteLine("Parallel merge:   " + string.Join(", ", parallel));
        _output.WriteLine();
    }

    private void DemonstrateTaskExecution()
    {
        _output.WriteLine();
        _output.WriteLine("Resilient task execution");

        var executor = new ResilientTaskExecutor(
            new DefaultTaskRunner(),
            NullLogger<ResilientTaskExecutor>.Instance,
            new TaskExecutionOptions { MaxRetries = 3 });

        executor.TryAdd("LoadWorkspace");
        executor.TryAdd("Transient-sync");
        executor.TryAdd("Fail-publish");
        executor.TryAdd(null);
        executor.TryAdd("");
        executor.TryAdd("Crash-notify");
        executor.TryAdd("PublishDigest");

        var report = executor.ExecuteAll();

        _output.WriteLine("Succeeded: " + string.Join(", ", report.SucceededTasks));
        _output.WriteLine("Failed: " + string.Join(", ", report.FailedTasks));
        _output.WriteLine($"Completed: {report.CompletedCount}");
        _output.WriteLine($"Failed count: {report.FailedCount}");
        _output.WriteLine($"Rejected: {report.RejectedCount}");
        _output.WriteLine($"Retries: {report.RetryCount}");
        _output.WriteLine($"Execution time: {report.ExecutionTime.TotalMilliseconds:F3} ms");
        _output.WriteLine();
    }

    private void RunPerformanceComparisons()
    {
        _output.WriteLine();
        _output.WriteLine("Performance comparisons");
        _output.WriteLine("Running the actual AVL, heap, sorting, and task-execution benchmarks.");

        if (!_useFullBenchmarks)
        {
            _output.WriteLine("Using reduced benchmark sizes for this run.");
        }

        var treeOptions = new BenchmarkOptions
        {
            WarmupRuns = _useFullBenchmarks ? 20 : 1,
            MeasuredRuns = _useFullBenchmarks ? 10 : 2,
            BinarySearchTreeSize = _useFullBenchmarks ? 2_000 : 40
        };
        BinaryTreeComparisonRunner.WriteReport(_output, BinaryTreeComparisonRunner.Run(treeOptions), treeOptions);

        var queueOptions = new BenchmarkOptions
        {
            WarmupRuns = _useFullBenchmarks ? 20 : 1,
            MeasuredRuns = _useFullBenchmarks ? 10 : 2,
            PriorityQueueSize = _useFullBenchmarks ? 1_500 : 40
        };
        PriorityQueueComparisonRunner.WriteReport(_output, PriorityQueueComparisonRunner.Run(queueOptions), queueOptions);

        var sortingOptions = new BenchmarkOptions
        {
            WarmupRuns = _useFullBenchmarks ? 8 : 1,
            MeasuredRuns = _useFullBenchmarks ? 10 : 2
        };
        SortingComparisonRunner.WriteReport(_output, SortingComparisonRunner.Run(sortingOptions), sortingOptions);

        var taskOptions = new BenchmarkOptions
        {
            WarmupRuns = _useFullBenchmarks ? 8 : 1,
            MeasuredRuns = _useFullBenchmarks ? 10 : 2,
            TaskCount = _useFullBenchmarks ? 20_000 : 20
        };
        TaskExecutionComparisonRunner.WriteReport(_output, TaskExecutionComparisonRunner.Run(taskOptions), taskOptions);
    }
}
