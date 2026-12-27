namespace SwiftCollab.App.Optimization;

/// <summary>
/// AVL node. Height is stored on the node so balance checks and
/// rotations stay O(1) instead of walking the subtree again.
/// </summary>
public sealed class AvlTreeNode
{
    public AvlTreeNode(int value)
    {
        Value = value;
        Height = 1;
    }

    public int Value { get; }

    public AvlTreeNode? Left { get; set; }

    public AvlTreeNode? Right { get; set; }

    /// <summary>
    /// Number of levels in the subtree rooted at this node.
    /// A leaf has height 1. A missing child is treated as height 0.
    /// </summary>
    public int Height { get; set; }
}
