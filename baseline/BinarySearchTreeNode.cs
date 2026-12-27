namespace SwiftCollab.App.Baseline;

/// <summary>
/// Baseline binary-search-tree node. Each node stores an integer value
/// and references to its left and right children.
/// </summary>
public sealed class BinarySearchTreeNode
{
    public BinarySearchTreeNode(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public BinarySearchTreeNode? Left { get; set; }

    public BinarySearchTreeNode? Right { get; set; }
}
