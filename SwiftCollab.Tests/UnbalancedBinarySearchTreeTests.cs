using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;

namespace SwiftCollab.Tests;

public class UnbalancedBinarySearchTreeTests
{
    [Test]
    public void Insert_And_InOrderTraversal_ReturnsSortedValues()
    {
        var tree = new UnbalancedBinarySearchTree();
        foreach (var value in new[] { 8, 3, 10, 1, 6, 14, 4, 7, 13 })
        {
            tree.Insert(value);
        }

        Assert.That(tree.InOrderTraversal(), Is.EqualTo(new[] { 1, 3, 4, 6, 7, 8, 10, 13, 14 }));
        Assert.That(tree.Count, Is.EqualTo(9));
    }

    [Test]
    public void Search_FindsInsertedValues_AndRejectsMissingValues()
    {
        var tree = new UnbalancedBinarySearchTree();
        tree.Insert(5);
        tree.Insert(2);
        tree.Insert(9);

        Assert.That(tree.Search(5), Is.True);
        Assert.That(tree.Search(2), Is.True);
        Assert.That(tree.Search(9), Is.True);
        Assert.That(tree.Search(7), Is.False);
        Assert.That(tree.Search(0), Is.False);
    }

    [Test]
    public void Insert_IgnoresDuplicateValues()
    {
        var tree = new UnbalancedBinarySearchTree();
        tree.Insert(4);
        tree.Insert(4);

        Assert.That(tree.Count, Is.EqualTo(1));
        Assert.That(tree.InOrderTraversal(), Is.EqualTo(new[] { 4 }));
    }

    [Test]
    public void SortedInsertion_CreatesDegenerateTree()
    {
        var tree = new UnbalancedBinarySearchTree();
        foreach (var value in DeterministicDatasets.CreateSortedIntegers(12))
        {
            tree.Insert(value);
        }

        Assert.That(tree.Height(), Is.EqualTo(12));
        Assert.That(tree.Root, Is.Not.Null);
        Assert.That(tree.Root!.Left, Is.Null);
        Assert.That(tree.InOrderTraversal(), Is.EqualTo(DeterministicDatasets.CreateSortedIntegers(12)));
    }
}
