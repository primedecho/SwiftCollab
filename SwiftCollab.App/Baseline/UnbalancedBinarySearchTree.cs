namespace SwiftCollab.App.Baseline;

/// <summary>
/// Educational unbalanced binary search tree.
/// Insertion and search walk the tree recursively and do not rebalance.
/// Sorted input therefore degenerates into a linked list.
/// </summary>
public sealed class UnbalancedBinarySearchTree
{
    public BinarySearchTreeNode? Root { get; private set; }

    public int Count { get; private set; }

    public void Insert(int value)
    {
        Root = InsertRecursive(Root, value);
    }

    public bool Search(int value)
    {
        return SearchRecursive(Root, value);
    }

    public IReadOnlyList<int> InOrderTraversal()
    {
        var values = new List<int>(Count);
        TraverseInOrder(Root, values);
        return values;
    }

    public int Height()
    {
        return HeightRecursive(Root);
    }

    private BinarySearchTreeNode InsertRecursive(BinarySearchTreeNode? node, int value)
    {
        if (node is null)
        {
            Count++;
            return new BinarySearchTreeNode(value);
        }

        if (value < node.Value)
        {
            node.Left = InsertRecursive(node.Left, value);
        }
        else if (value > node.Value)
        {
            node.Right = InsertRecursive(node.Right, value);
        }

        return node;
    }

    private static bool SearchRecursive(BinarySearchTreeNode? node, int value)
    {
        if (node is null)
        {
            return false;
        }

        if (value == node.Value)
        {
            return true;
        }

        return value < node.Value
            ? SearchRecursive(node.Left, value)
            : SearchRecursive(node.Right, value);
    }

    private static void TraverseInOrder(BinarySearchTreeNode? node, List<int> values)
    {
        if (node is null)
        {
            return;
        }

        TraverseInOrder(node.Left, values);
        values.Add(node.Value);
        TraverseInOrder(node.Right, values);
    }

    private static int HeightRecursive(BinarySearchTreeNode? node)
    {
        if (node is null)
        {
            return 0;
        }

        return 1 + Math.Max(HeightRecursive(node.Left), HeightRecursive(node.Right));
    }
}
