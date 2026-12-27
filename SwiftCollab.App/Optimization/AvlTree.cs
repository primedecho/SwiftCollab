namespace SwiftCollab.App.Optimization;

/// <summary>
/// Self-balancing AVL binary search tree.
/// After every insertion the tree restores the AVL invariant:
/// every node has a balance factor of -1, 0 or 1.
/// That keeps height logarithmic, so search and insert stay O(log n)
/// even when values arrive already sorted.
/// Duplicate values are ignored, matching the original BST baseline.
/// </summary>
public sealed class AvlTree
{
    public AvlTreeNode? Root { get; private set; }

    public int Count { get; private set; }

    public void Insert(int value)
    {
        Root = InsertRecursive(Root, value);
    }

    /// <summary>
    /// Iterative search. Each comparison discards one child, so a
    /// balanced tree needs only O(log n) steps and no call-stack frames.
    /// </summary>
    public bool Search(int value)
    {
        var current = Root;

        while (current is not null)
        {
            if (value == current.Value)
            {
                return true;
            }

            current = value < current.Value ? current.Left : current.Right;
        }

        return false;
    }

    public IReadOnlyList<int> InOrderTraversal()
    {
        var values = new List<int>(Count);
        TraverseInOrder(Root, values);
        return values;
    }

    public int Height()
    {
        return NodeHeight(Root);
    }

    /// <summary>
    /// Balance factor = height(left) - height(right).
    /// A positive value means the left subtree is taller.
    /// AVL rebalancing starts when the absolute value exceeds 1.
    /// </summary>
    public static int GetBalanceFactor(AvlTreeNode? node)
    {
        if (node is null)
        {
            return 0;
        }

        return NodeHeight(node.Left) - NodeHeight(node.Right);
    }

    /// <summary>
    /// Left rotation lifts the right child. Used for RR and RL cases.
    /// Existing nodes are rewired; no new nodes are allocated.
    ///
    ///     x                 y
    ///      \               / \
    ///       y     =>      x   z
    ///      / \             \
    ///    T2   z            T2
    /// </summary>
    public static AvlTreeNode RotateLeft(AvlTreeNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(node.Right);

        var pivot = node.Right;
        var transferredSubtree = pivot.Left;

        pivot.Left = node;
        node.Right = transferredSubtree;

        UpdateHeight(node);
        UpdateHeight(pivot);
        return pivot;
    }

    /// <summary>
    /// Right rotation lifts the left child. Used for LL and LR cases.
    /// Existing nodes are rewired; no new nodes are allocated.
    ///
    ///       y             x
    ///      /             / \
    ///     x      =>     z   y
    ///    / \               /
    ///   z  T2             T2
    /// </summary>
    public static AvlTreeNode RotateRight(AvlTreeNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(node.Left);

        var pivot = node.Left;
        var transferredSubtree = pivot.Right;

        pivot.Right = node;
        node.Left = transferredSubtree;

        UpdateHeight(node);
        UpdateHeight(pivot);
        return pivot;
    }

    public bool SatisfiesAvlInvariants()
    {
        return CheckInvariants(Root, minExclusive: null, maxExclusive: null, out _);
    }

    private AvlTreeNode InsertRecursive(AvlTreeNode? node, int value)
    {
        if (node is null)
        {
            Count++;
            return new AvlTreeNode(value);
        }

        if (value < node.Value)
        {
            node.Left = InsertRecursive(node.Left, value);
        }
        else if (value > node.Value)
        {
            node.Right = InsertRecursive(node.Right, value);
        }
        else
        {
            // Duplicate values are ignored. The existing node is reused
            // so insertion does not allocate or disturb the current shape.
            return node;
        }

        UpdateHeight(node);
        return Rebalance(node, value);
    }

    /// <summary>
    /// Restores |balance factor| &lt;= 1 with at most two rotations.
    /// LL and RR need one rotation. LR and RL need a child rotation
    /// first so the taller grandchild becomes the new subtree root.
    /// </summary>
    private static AvlTreeNode Rebalance(AvlTreeNode node, int insertedValue)
    {
        var balance = GetBalanceFactor(node);

        // Left-Left: the new value went into the left child's left subtree.
        if (balance > 1 && insertedValue < node.Left!.Value)
        {
            return RotateRight(node);
        }

        // Right-Right: the new value went into the right child's right subtree.
        if (balance < -1 && insertedValue > node.Right!.Value)
        {
            return RotateLeft(node);
        }

        // Left-Right: rotate the left child left, then rotate this node right.
        if (balance > 1 && insertedValue > node.Left!.Value)
        {
            node.Left = RotateLeft(node.Left);
            return RotateRight(node);
        }

        // Right-Left: rotate the right child right, then rotate this node left.
        if (balance < -1 && insertedValue < node.Right!.Value)
        {
            node.Right = RotateRight(node.Right);
            return RotateLeft(node);
        }

        return node;
    }

    private static void TraverseInOrder(AvlTreeNode? node, List<int> values)
    {
        if (node is null)
        {
            return;
        }

        TraverseInOrder(node.Left, values);
        values.Add(node.Value);
        TraverseInOrder(node.Right, values);
    }

    private static int NodeHeight(AvlTreeNode? node)
    {
        return node?.Height ?? 0;
    }

    private static void UpdateHeight(AvlTreeNode node)
    {
        node.Height = 1 + Math.Max(NodeHeight(node.Left), NodeHeight(node.Right));
    }

    private static bool CheckInvariants(
        AvlTreeNode? node,
        int? minExclusive,
        int? maxExclusive,
        out int computedHeight)
    {
        if (node is null)
        {
            computedHeight = 0;
            return true;
        }

        if (minExclusive is not null && node.Value <= minExclusive)
        {
            computedHeight = 0;
            return false;
        }

        if (maxExclusive is not null && node.Value >= maxExclusive)
        {
            computedHeight = 0;
            return false;
        }

        if (!CheckInvariants(node.Left, minExclusive, node.Value, out var leftHeight) ||
            !CheckInvariants(node.Right, node.Value, maxExclusive, out var rightHeight))
        {
            computedHeight = 0;
            return false;
        }

        computedHeight = 1 + Math.Max(leftHeight, rightHeight);
        var balance = leftHeight - rightHeight;

        return node.Height == computedHeight && Math.Abs(balance) <= 1;
    }
}
