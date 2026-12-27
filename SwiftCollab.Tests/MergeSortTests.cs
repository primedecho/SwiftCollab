using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.Tests;

public class MergeSortTests
{
    private static readonly ParallelMergeSort ForcedParallel = new(new ParallelMergeSortOptions
    {
        ParallelThreshold = 4,
        MaxDegreeOfParallelism = 4
    });

    [Test]
    public void AllImplementations_HandleEmptyAndSingleElementArrays()
    {
        AssertAllImplementationsMatch([], []);
        AssertAllImplementationsMatch([42], [42]);
        AssertAllImplementationsMatch([-7], [-7]);
    }

    [Test]
    public void AllImplementations_SortDuplicatesNegativesAndMixedValues()
    {
        var values = new[] { 4, -1, 4, 0, -8, 3, -1, 2 };

        AssertAllImplementationsMatch(values, [-8, -1, -1, 0, 2, 3, 4, 4]);
    }

    [Test]
    public void AllImplementations_HandleAlreadySortedAndReverseSortedInput()
    {
        AssertAllImplementationsMatch([1, 2, 3, 4, 5], [1, 2, 3, 4, 5]);
        AssertAllImplementationsMatch([5, 4, 3, 2, 1], [1, 2, 3, 4, 5]);
        AssertAllImplementationsMatch(
            DeterministicDatasets.CreateReverseSortedIntegers(64),
            DeterministicDatasets.CreateSortedIntegers(64));
    }

    [Test]
    public void AllImplementations_ProduceIdenticalResults_OnDeterministicDatasets()
    {
        foreach (var source in new[]
                 {
                     DeterministicDatasets.CreateShuffledIntegers(250),
                     DeterministicDatasets.CreateIntegersWithDuplicatesAndNegatives(250),
                     DeterministicDatasets.CreateSortedIntegers(128),
                     DeterministicDatasets.CreateReverseSortedIntegers(128)
                 })
        {
            var expected = (int[])source.Clone();
            Array.Sort(expected);
            AssertAllImplementationsMatch(source, expected);
        }
    }

    [Test]
    public void MergeSort_ReusesInstanceAcrossSuccessiveSorts()
    {
        var sorter = new MergeSort();
        var first = new[] { 3, 1, 2 };
        var second = new[] { 9, -4, 9, 0 };

        sorter.Sort(first);
        sorter.Sort(second);

        Assert.That(first, Is.EqualTo(new[] { 1, 2, 3 }));
        Assert.That(second, Is.EqualTo(new[] { -4, 0, 9, 9 }));
    }

    [Test]
    public void ParallelMergeSort_RejectsInvalidOptions()
    {
        Assert.That(
            () => new ParallelMergeSort(new ParallelMergeSortOptions { ParallelThreshold = 1 }),
            Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(
            () => new ParallelMergeSort(new ParallelMergeSortOptions { MaxDegreeOfParallelism = 0 }),
            Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void Sort_NullArray_ThrowsForEveryImplementation()
    {
        Assert.That(() => BubbleSort.Sort(null!), Throws.ArgumentNullException);
        Assert.That(() => new MergeSort().Sort(null!), Throws.ArgumentNullException);
        Assert.That(() => new ParallelMergeSort().Sort(null!), Throws.ArgumentNullException);
    }

    private static void AssertAllImplementationsMatch(int[] source, int[] expected)
    {
        var bubble = (int[])source.Clone();
        var sequential = (int[])source.Clone();
        var parallel = (int[])source.Clone();
        var forcedParallel = (int[])source.Clone();

        BubbleSort.Sort(bubble);
        new MergeSort().Sort(sequential);
        new ParallelMergeSort().Sort(parallel);
        ForcedParallel.Sort(forcedParallel);

        Assert.That(bubble, Is.EqualTo(expected));
        Assert.That(sequential, Is.EqualTo(expected));
        Assert.That(parallel, Is.EqualTo(expected));
        Assert.That(forcedParallel, Is.EqualTo(expected));
        Assert.That(sequential, Is.EqualTo(bubble));
        Assert.That(parallel, Is.EqualTo(bubble));
        Assert.That(forcedParallel, Is.EqualTo(bubble));
    }
}
