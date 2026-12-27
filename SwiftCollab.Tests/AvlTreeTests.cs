using SwiftCollab.App.Benchmarks;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.Tests;

public class AvlTreeTests
{
    [Test]
    public void EmptyTree_HasZeroHeight_AndFindsNothing()
    {
        var tree = new AvlTree();

        Assert.That(tree.Root, Is.Null);
        Assert.That(tree.Count, Is.EqualTo(0));
        Assert.That(tree.Height(), Is.EqualTo(0));
        Assert.That(tree.Search(1), Is.False);
        Assert.That(tree.InOrderTraversal(), Is.Empty);
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
    }

    [Test]
    public void SingleNode_IsSearchable_AndBalanced()
    {
        var tree = new AvlTree();
        tree.Insert(42);

        Assert.That(tree.Count, Is.EqualTo(1));
        Assert.That(tree.Height(), Is.EqualTo(1));
        Assert.That(tree.Root!.Value, Is.EqualTo(42));
        Assert.That(tree.Search(42), Is.True);
        Assert.That(tree.Search(7), Is.False);
        Assert.That(tree.InOrderTraversal(), Is.EqualTo(new[] { 42 }));
        Assert.That(AvlTree.GetBalanceFactor(tree.Root), Is.EqualTo(0));
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
    }

    [Test]
    public void MultipleInsertions_PreserveSearchAndSortedTraversal()
    {
        var tree = InsertAll(8, 3, 10, 1, 6, 14, 4, 7, 13);

        Assert.That(tree.Count, Is.EqualTo(9));
        Assert.That(tree.InOrderTraversal(), Is.EqualTo(new[] { 1, 3, 4, 6, 7, 8, 10, 13, 14 }));
        Assert.That(tree.Search(6), Is.True);
        Assert.That(tree.Search(14), Is.True);
        Assert.That(tree.Search(9), Is.False);
        Assert.That(tree.Search(0), Is.False);
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
    }

    [Test]
    public void SortedInput_StaysBalanced_AndKeepsLogarithmicHeight()
    {
        var values = DeterministicDatasets.CreateSortedIntegers(31);
        var tree = InsertAll(values);

        Assert.That(tree.InOrderTraversal(), Is.EqualTo(values));
        Assert.That(tree.Height(), Is.LessThan(values.Length));
        Assert.That(tree.Height(), Is.LessThanOrEqualTo(MaxAvlHeight(values.Length)));
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
        Assert.That(values.All(tree.Search), Is.True);
    }

    [Test]
    public void ReverseSortedInput_StaysBalanced_AndKeepsLogarithmicHeight()
    {
        var values = DeterministicDatasets.CreateReverseSortedIntegers(31);
        var tree = InsertAll(values);

        Assert.That(tree.InOrderTraversal(), Is.EqualTo(DeterministicDatasets.CreateSortedIntegers(31)));
        Assert.That(tree.Height(), Is.LessThanOrEqualTo(MaxAvlHeight(values.Length)));
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
        Assert.That(tree.Search(1), Is.True);
        Assert.That(tree.Search(31), Is.True);
        Assert.That(tree.Search(32), Is.False);
    }

    [Test]
    public void NegativeAndZeroValues_StayOrderedAndBalanced()
    {
        var tree = InsertAll(0, -5, 7, -5, 3, 0, -12, 4, 7, 1);

        Assert.That(tree.Count, Is.EqualTo(7));
        Assert.That(tree.InOrderTraversal(), Is.EqualTo(new[] { -12, -5, 0, 1, 3, 4, 7 }));
        Assert.That(tree.Search(-12), Is.True);
        Assert.That(tree.Search(0), Is.True);
        Assert.That(tree.Search(-1), Is.False);
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
    }

    [Test]
    public void DuplicateValues_AreIgnored_AndDoNotChangeShape()
    {
        var tree = InsertAll(10, 5, 15);
        var heightBefore = tree.Height();
        var rootBefore = tree.Root;

        tree.Insert(10);
        tree.Insert(5);
        tree.Insert(15);

        Assert.That(tree.Count, Is.EqualTo(3));
        Assert.That(tree.Height(), Is.EqualTo(heightBefore));
        Assert.That(tree.Root, Is.SameAs(rootBefore));
        Assert.That(tree.InOrderTraversal(), Is.EqualTo(new[] { 5, 10, 15 }));
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
    }

    [Test]
    public void LeftLeftInsertion_PerformsRightRotation()
    {
        var tree = InsertAll(30, 20, 10);

        Assert.That(tree.Root!.Value, Is.EqualTo(20));
        Assert.That(tree.Root.Left!.Value, Is.EqualTo(10));
        Assert.That(tree.Root.Right!.Value, Is.EqualTo(30));
        Assert.That(tree.Height(), Is.EqualTo(2));
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
    }

    [Test]
    public void RightRightInsertion_PerformsLeftRotation()
    {
        var tree = InsertAll(10, 20, 30);

        Assert.That(tree.Root!.Value, Is.EqualTo(20));
        Assert.That(tree.Root.Left!.Value, Is.EqualTo(10));
        Assert.That(tree.Root.Right!.Value, Is.EqualTo(30));
        Assert.That(tree.Height(), Is.EqualTo(2));
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
    }

    [Test]
    public void LeftRightInsertion_PerformsLeftThenRightRotation()
    {
        var tree = InsertAll(30, 10, 20);

        Assert.That(tree.Root!.Value, Is.EqualTo(20));
        Assert.That(tree.Root.Left!.Value, Is.EqualTo(10));
        Assert.That(tree.Root.Right!.Value, Is.EqualTo(30));
        Assert.That(tree.Height(), Is.EqualTo(2));
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
    }

    [Test]
    public void RightLeftInsertion_PerformsRightThenLeftRotation()
    {
        var tree = InsertAll(10, 30, 20);

        Assert.That(tree.Root!.Value, Is.EqualTo(20));
        Assert.That(tree.Root.Left!.Value, Is.EqualTo(10));
        Assert.That(tree.Root.Right!.Value, Is.EqualTo(30));
        Assert.That(tree.Height(), Is.EqualTo(2));
        Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
    }

    [Test]
    public void RotateLeft_And_RotateRight_RewireExistingNodes()
    {
        var unbalancedRight = new AvlTreeNode(10)
        {
            Right = new AvlTreeNode(20)
            {
                Right = new AvlTreeNode(30)
            }
        };
        unbalancedRight.Right.Height = 2;
        unbalancedRight.Height = 3;

        var leftRotated = AvlTree.RotateLeft(unbalancedRight);

        Assert.That(leftRotated.Value, Is.EqualTo(20));
        Assert.That(leftRotated.Left!.Value, Is.EqualTo(10));
        Assert.That(leftRotated.Right!.Value, Is.EqualTo(30));
        Assert.That(leftRotated.Height, Is.EqualTo(2));

        var unbalancedLeft = new AvlTreeNode(30)
        {
            Left = new AvlTreeNode(20)
            {
                Left = new AvlTreeNode(10)
            }
        };
        unbalancedLeft.Left.Height = 2;
        unbalancedLeft.Height = 3;

        var rightRotated = AvlTree.RotateRight(unbalancedLeft);

        Assert.That(rightRotated.Value, Is.EqualTo(20));
        Assert.That(rightRotated.Left!.Value, Is.EqualTo(10));
        Assert.That(rightRotated.Right!.Value, Is.EqualTo(30));
        Assert.That(rightRotated.Height, Is.EqualTo(2));
    }

    [Test]
    public void LargerSortedAndShuffledTrees_KeepAvlInvariants()
    {
        foreach (var values in new[]
                 {
                     DeterministicDatasets.CreateSortedIntegers(200),
                     DeterministicDatasets.CreateReverseSortedIntegers(200),
                     DeterministicDatasets.CreateShuffledIntegers(200)
                 })
        {
            var tree = InsertAll(values);

            Assert.That(tree.Count, Is.EqualTo(values.Length));
            Assert.That(tree.InOrderTraversal(), Is.EqualTo(values.OrderBy(value => value).ToArray()));
            Assert.That(tree.Height(), Is.LessThanOrEqualTo(MaxAvlHeight(values.Length)));
            Assert.That(tree.SatisfiesAvlInvariants(), Is.True);
        }
    }

    private static AvlTree InsertAll(params int[] values)
    {
        var tree = new AvlTree();
        foreach (var value in values)
        {
            tree.Insert(value);
        }

        return tree;
    }

    /// <summary>
    /// AVL trees with n nodes have height at most floor(1.44 * log2(n + 2)).
    /// The extra margin keeps the assertion independent of a single formula edge.
    /// </summary>
    private static int MaxAvlHeight(int count)
    {
        return (int)Math.Ceiling(1.45 * Math.Log2(count + 2)) + 1;
    }
}
