using SwiftCollab.App;

namespace SwiftCollab.Tests;

public class ConsoleMenuTests
{
    [Test]
    public void Option1_DemonstratesAvlTraversalAndSearch()
    {
        var output = RunMenu("1", "6");

        Assert.That(output, Does.Contain("Optimized AVL tree"));
        Assert.That(output, Does.Contain("In-order traversal: 1, 3, 4, 6, 7, 8, 10, 13, 14"));
        Assert.That(output, Does.Contain("Search 6: True"));
        Assert.That(output, Does.Contain("Search 9: False"));
        Assert.That(output, Does.Contain("Height after sorted inserts:"));
        Assert.That(output, Does.Contain("Exiting SwiftCollab."));
    }

    [Test]
    public void Option2_ShowsPriorityQueueProcessingOrder()
    {
        var output = RunMenu("2", "6");

        Assert.That(output, Does.Contain("Optimized API request priority queue"));
        Assert.That(output, Does.Contain("Next request: /api/health (priority 1)"));
        Assert.That(output, Does.Contain("/api/audit (priority 1)"));
        Assert.That(output, Does.Contain("/api/users (priority 3)"));
        Assert.That(output, Does.Contain("/api/metrics (priority 3)"));
        Assert.That(output, Does.Contain("/api/reports (priority 5)"));
        Assert.That(output, Does.Contain("Empty queue dequeue succeeded: False"));
    }

    [Test]
    public void Option3_ShowsOriginalAndSortedDatasets()
    {
        var output = RunMenu("3", "6");

        Assert.That(output, Does.Contain("Original dataset:"));
        Assert.That(output, Does.Contain("Bubble sort:"));
        Assert.That(output, Does.Contain("Merge sort:"));
        Assert.That(output, Does.Contain("Parallel merge:"));
        Assert.That(output, Does.Contain("1, 2, 3, 4, 5, 6, 7, 8, 9, 10"));
    }

    [Test]
    public void Option4_ShowsTaskSuccessAndFailureStatistics()
    {
        var output = RunMenu("4", "6");

        Assert.That(output, Does.Contain("Resilient task execution"));
        Assert.That(output, Does.Contain("Succeeded: LoadWorkspace, Transient-sync, PublishDigest"));
        Assert.That(output, Does.Contain("Failed: Fail-publish, Crash-notify"));
        Assert.That(output, Does.Contain("Completed: 3"));
        Assert.That(output, Does.Contain("Failed count: 2"));
        Assert.That(output, Does.Contain("Rejected: 2"));
        Assert.That(output, Does.Contain("Retries:"));
    }

    [Test]
    public void Option5_RunsActualPerformanceComparisons()
    {
        var output = RunMenu("5", "6");

        Assert.That(output, Does.Contain("Performance comparisons"));
        Assert.That(output, Does.Contain("SwiftCollab binary tree comparison"));
        Assert.That(output, Does.Contain("SwiftCollab priority queue comparison"));
        Assert.That(output, Does.Contain("SwiftCollab sorting comparison"));
        Assert.That(output, Does.Contain("SwiftCollab task execution comparison"));
        Assert.That(output, Does.Contain("AVL height:"));
        Assert.That(output, Does.Contain("Heap batch enqueue median:"));
    }

    [Test]
    public void Option6_ExitsTheMenu()
    {
        var output = RunMenu("6");

        Assert.That(output, Does.Contain("Exiting SwiftCollab."));
        Assert.That(output, Does.Not.Contain("Optimized AVL tree"));
    }

    [Test]
    public void InvalidInput_IsRejectedAndTheMenuContinues()
    {
        var output = RunMenu("abc", "", "9", "1", "6");

        Assert.That(output, Does.Contain("Invalid option. Enter a number from 1 to 6."));
        Assert.That(output.Split("Invalid option. Enter a number from 1 to 6.").Length - 1, Is.EqualTo(3));
        Assert.That(output, Does.Contain("Optimized AVL tree"));
        Assert.That(output, Does.Contain("Exiting SwiftCollab."));
    }

    private static string RunMenu(params string[] inputs)
    {
        using var reader = new StringReader(string.Join(Environment.NewLine, inputs) + Environment.NewLine);
        using var writer = new StringWriter();
        new ConsoleMenu(reader, writer, useFullBenchmarks: false).Run();
        return writer.ToString();
    }
}
