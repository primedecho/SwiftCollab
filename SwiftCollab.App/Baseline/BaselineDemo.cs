using SwiftCollab.App.Benchmarks;

namespace SwiftCollab.App.Baseline;

public static class BaselineDemo
{
    public static void Run(TextWriter output)
    {
        output.WriteLine("SwiftCollab baseline demonstrations");
        output.WriteLine();

        DemonstrateBinarySearchTree(output);
        DemonstratePriorityQueue(output);
        DemonstrateBubbleSort(output);
        DemonstrateTaskExecutor(output);
    }

    private static void DemonstrateBinarySearchTree(TextWriter output)
    {
        var tree = new UnbalancedBinarySearchTree();
        foreach (var value in new[] { 8, 3, 10, 1, 6, 14, 4, 7, 13 })
        {
            tree.Insert(value);
        }

        output.WriteLine("Unbalanced binary search tree");
        output.WriteLine("In-order traversal: " + string.Join(", ", tree.InOrderTraversal()));
        output.WriteLine($"Search 6: {tree.Search(6)}");
        output.WriteLine($"Search 9: {tree.Search(9)}");
        output.WriteLine($"Height after mixed inserts: {tree.Height()}");

        var degenerate = new UnbalancedBinarySearchTree();
        foreach (var value in DeterministicDatasets.CreateSortedIntegers(8))
        {
            degenerate.Insert(value);
        }

        output.WriteLine($"Height after inserting 1..8 in order: {degenerate.Height()}");
        output.WriteLine();
    }

    private static void DemonstratePriorityQueue(TextWriter output)
    {
        var queue = new ListBasedPriorityQueue();
        queue.Enqueue(new ApiRequest("/api/reports", 5));
        queue.Enqueue(new ApiRequest("/api/health", 1));
        queue.Enqueue(new ApiRequest("/api/users", 3));
        queue.Enqueue(new ApiRequest("/api/audit", 1));

        output.WriteLine("List-based API request priority queue");
        output.WriteLine("Queue after insertions: " + string.Join("; ", queue.Snapshot()));

        while (!queue.IsEmpty)
        {
            output.WriteLine("Dequeued: " + queue.Dequeue());
        }

        output.WriteLine();
    }

    private static void DemonstrateBubbleSort(TextWriter output)
    {
        var values = DeterministicDatasets.CreateShuffledIntegers(10);
        output.WriteLine("Bubble sort");
        output.WriteLine("Before: " + string.Join(", ", values));
        BubbleSort.Sort(values);
        output.WriteLine("After:  " + string.Join(", ", values));
        output.WriteLine();
    }

    private static void DemonstrateTaskExecutor(TextWriter output)
    {
        var executor = new TaskExecutor();
        executor.Enqueue("LoadWorkspace");
        executor.Enqueue("SyncMembers");
        executor.Enqueue("PublishDigest");

        executor.ExecuteAll();

        output.WriteLine("Original TaskExecutor");
        output.WriteLine("Executed: " + string.Join(", ", executor.ExecutedTasks));
        output.WriteLine();

        var failing = new TaskExecutor();
        failing.Enqueue("LoadWorkspace");
        failing.Enqueue("Fail-publish");
        failing.Enqueue("NotifyTeam");

        try
        {
            failing.ExecuteAll();
        }
        catch (InvalidOperationException exception)
        {
            output.WriteLine("Non-resilient failure: " + exception.Message);
            output.WriteLine("Executed before abort: " + string.Join(", ", failing.ExecutedTasks));
            output.WriteLine($"Remaining queued tasks: {failing.PendingCount}");
        }
    }
}
