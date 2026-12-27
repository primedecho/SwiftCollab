using SwiftCollab.App.Benchmarks;

namespace SwiftCollab.Tests;

public class SortingComparisonTests
{
    [Test]
    public void Run_ProducesMeasurementsForEveryAlgorithm()
    {
        var options = new BenchmarkOptions
        {
            WarmupRuns = 1,
            MeasuredRuns = 2,
            Seed = DeterministicDatasets.DefaultSeed
        };

        var results = SortingComparisonRunner.Run(options);

        Assert.That(results, Has.Count.EqualTo(SortingComparisonRunner.DefaultSizes.Length + 3));
        Assert.That(results.All(result => result.BubbleSort.RunTimesMilliseconds.Count == 2), Is.True);
        Assert.That(results.All(result => result.SequentialMergeSort.MedianMilliseconds >= 0), Is.True);
        Assert.That(results.All(result => result.ParallelMergeSort.MedianMilliseconds >= 0), Is.True);
    }
}
