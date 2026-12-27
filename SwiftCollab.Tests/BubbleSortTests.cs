using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;

namespace SwiftCollab.Tests;

public class BubbleSortTests
{
    [Test]
    public void Sort_OrdersReverseSortedValues()
    {
        var values = new[] { 5, 4, 3, 2, 1 };

        BubbleSort.Sort(values);

        Assert.That(values, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
    }

    [Test]
    public void Sort_OrdersShuffledDeterministicValues()
    {
        var values = DeterministicDatasets.CreateShuffledIntegers(25);
        var expected = DeterministicDatasets.CreateSortedIntegers(25);

        BubbleSort.Sort(values);

        Assert.That(values, Is.EqualTo(expected));
    }

    [Test]
    public void Sort_LeavesAlreadySortedAndEmptyArraysUnchanged()
    {
        var sorted = new[] { 1, 2, 3 };
        var empty = Array.Empty<int>();

        BubbleSort.Sort(sorted);
        BubbleSort.Sort(empty);

        Assert.That(sorted, Is.EqualTo(new[] { 1, 2, 3 }));
        Assert.That(empty, Is.Empty);
    }

    [Test]
    public void Sort_NullArray_Throws()
    {
        Assert.That(() => BubbleSort.Sort(null!), Throws.ArgumentNullException);
    }
}
