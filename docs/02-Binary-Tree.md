# Optimizing the binary tree

Activity 1 replaces the unbalanced binary search tree with a self-balancing AVL tree. The original implementation remains in [`SwiftCollab.App/Baseline/`](../SwiftCollab.App/Baseline/) so later comparisons can still use the educational baseline. The optimized tree lives in [`SwiftCollab.App/Optimization/`](../SwiftCollab.App/Optimization/).

Measured insertion time, search time, and height are in [`benchmarks/01-Binary-Tree.md`](../benchmarks/01-Binary-Tree.md).

## Original limitation

`UnbalancedBinarySearchTree` inserts and searches recursively and never rotates. Mixed input often stays reasonably short, but already-sorted or reverse-sorted input degenerates into a linked list. On the comparison dataset of 2,000 sorted values, the baseline height is 2,000. Search then walks one node at a time and becomes linear.

The original tree also uses recursive search, which adds a call-stack frame for every level.

## AVL design

`AvlTree` keeps the binary-search ordering of the baseline and adds automatic rebalancing after insertion.

Each `AvlTreeNode` stores:

- an integer `Value`
- `Left` and `Right` child references
- a cached `Height`

A missing child has height 0. A leaf has height 1. Caching height makes every later balance check O(1).

### Duplicate values

Duplicate values are ignored. If `Insert` reaches a node that already stores the requested value, the method returns that existing node. No new node is allocated, `Count` is unchanged, and the tree shape stays the same.

This matches the original BST baseline, so both trees store the same set of unique integers. The trees behave as sets, not multisets.

### Insertion and rebalancing

Insertion still walks left or right by comparing values. After a new leaf is attached, the recursion unwinds and each ancestor:

1. refreshes its cached height
2. computes `balance factor = height(left) - height(right)`
3. rotates if the absolute balance factor is greater than 1

The four cases are:

| Case | Shape after insertion | Repair |
| --- | --- | --- |
| Left-Left | New value went into the left child's left subtree | One right rotation |
| Right-Right | New value went into the right child's right subtree | One left rotation |
| Left-Right | New value went into the left child's right subtree | Left-rotate the left child, then right-rotate the node |
| Right-Left | New value went into the right child's left subtree | Right-rotate the right child, then left-rotate the node |

Rotations only rewire existing nodes. They do not allocate replacement nodes.

### Why rotations improve performance

A rotation changes parent-child links so a taller subtree moves up by one level. After the repair, both child heights differ by at most one. The tree therefore cannot grow a long spine of single-child nodes.

AVL height is bounded by about `1.44 log2(n)`. Insert and search therefore stay logarithmic even when values arrive in sorted order. The original tree has no such bound.

### Search

`AvlTree.Search` is iterative. Each comparison discards the left or right child and continues from the remaining node. The balanced height keeps the loop short, and the iterative walk avoids the recursive call overhead used by the baseline.

A successful search returns as soon as the value is found. An unsuccessful search stops when the walk reaches a missing child.

### In-order traversal

In-order traversal still visits left subtree, node, then right subtree. Because both trees are binary search trees, the traversal returns values in ascending order. Rebalancing changes shape, not sorted order.

## Theoretical complexity

| Operation | Unbalanced BST, mixed input | Unbalanced BST, sorted input | AVL tree, any insertion order |
| --- | --- | --- | --- |
| Insert | O(log n) average | O(n) | O(log n) |
| Search | O(log n) average | O(n) | O(log n) |
| In-order traversal | O(n) | O(n) | O(n) |
| Rotation | Not used | Not used | O(1) |
| Height / balance factor | O(n) recursive walk | O(n) | O(1) from cached height |

AVL insertion can perform a constant amount of extra work for height updates and at most two rotations. That overhead is visible on already well-shaped mixed input, where the unbalanced tree may insert slightly faster. The AVL tree wins when input order would otherwise destroy balance, and its shorter height also reduces search time.

Space complexity remains O(n) for the nodes. AVL recursion depth is O(log n), while a degenerate baseline tree can recurse to depth n.

## Development decisions

- The baseline tree was kept unchanged so the comparison uses the original recursive, non-balancing implementation.
- Duplicate handling stayed the same on both trees: ignore repeats and keep the first inserted node.
- Height is stored on each AVL node to avoid recomputing subtree height during every balance check.
- Search was made iterative because lookup does not need to unwind or rebalance.
- Insertion stayed recursive because rebalancing happens on the path back to the root.
- Rotations reuse nodes. The only allocation on insert is the new leaf for a value that is not already present.
- The comparison runner builds both trees from the same shuffled, sorted, and reverse-sorted datasets, with the same seed, warm-up count, and measured-run count.

## Verification

```powershell
dotnet build SwiftCollab.sln
dotnet test SwiftCollab.sln
dotnet run --project SwiftCollab.App -c Release -- --compare-binary-tree
```

The NUnit suite covers empty trees, a single node, mixed insertions, successful and unsuccessful searches, sorted and reverse-sorted input, duplicates, in-order traversal, AVL height and balance invariants, and all four rotation scenarios.
