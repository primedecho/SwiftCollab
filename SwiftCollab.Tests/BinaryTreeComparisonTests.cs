using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.Tests;

public class BinaryTreeComparisonTests
{
    [Test]
    public void IdenticalSortedDataset_AvlTreeIsShorterThanUnbalancedTree()
    {
        var values = DeterministicDatasets.CreateSortedIntegers(64);
        var baseline = new UnbalancedBinarySearchTree();
        var optimized = new AvlTree();

        foreach (var value in values)
        {
            baseline.Insert(value);
            optimized.Insert(value);
        }

        Assert.That(baseline.InOrderTraversal(), Is.EqualTo(optimized.InOrderTraversal()));
        Assert.That(baseline.Height(), Is.EqualTo(values.Length));
        Assert.That(optimized.Height(), Is.LessThan(baseline.Height()));
        Assert.That(optimized.SatisfiesAvlInvariants(), Is.True);
        Assert.That(values.All(optimized.Search), Is.True);
    }

    [Test]
    public void Run_ProducesComparableMeasurementsForEveryDataset()
    {
        var options = new BenchmarkOptions
        {
            WarmupRuns = 1,
            MeasuredRuns = 2,
            BinarySearchTreeSize = 40,
            Seed = DeterministicDatasets.DefaultSeed
        };

        var results = BinaryTreeComparisonRunner.Run(options);

        Assert.That(results, Has.Count.EqualTo(3));
        Assert.That(results.All(result => result.OptimizedHeight <= result.BaselineHeight), Is.True);
        Assert.That(results.All(result => result.BaselineInsertion.RunTimesMilliseconds.Count == 2), Is.True);
        Assert.That(results.All(result => result.OptimizedSearch.MedianMilliseconds >= 0), Is.True);
    }
}
