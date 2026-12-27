using SwiftCollab.App.Benchmarks;

namespace SwiftCollab.Tests;

public class BaselineBenchmarkTests
{
    [Test]
    public void Run_ProducesMeasuredResultsForEveryBaseline()
    {
        var options = new BenchmarkOptions
        {
            WarmupRuns = 1,
            MeasuredRuns = 2,
            BinarySearchTreeSize = 40,
            PriorityQueueSize = 30,
            BubbleSortSize = 40,
            TaskCount = 50,
            Seed = DeterministicDatasets.DefaultSeed
        };

        var results = BaselineBenchmarkRunner.Run(options);

        Assert.That(results, Has.Count.EqualTo(6));
        Assert.That(results.All(result => result.RunTimesMilliseconds.Count == 2), Is.True);
        Assert.That(results.All(result => result.MedianMilliseconds >= 0), Is.True);
    }
}
