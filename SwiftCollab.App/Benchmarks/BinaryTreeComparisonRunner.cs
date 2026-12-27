using SwiftCollab.App.Baseline;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.App.Benchmarks;

/// <summary>
/// Compares the original unbalanced BST with the AVL tree on identical
/// datasets. Insertion, search and height are recorded separately so a
/// later stage can repeat the same measurements.
/// </summary>
public static class BinaryTreeComparisonRunner
{
    public static IReadOnlyList<BinaryTreeComparisonResult> Run(BenchmarkOptions? options = null)
    {
        options ??= new BenchmarkOptions();

        return
        [
            Compare("shuffled unique integers", DeterministicDatasets.CreateShuffledIntegers(options.BinarySearchTreeSize, options.Seed), options),
            Compare("already-sorted integers", DeterministicDatasets.CreateSortedIntegers(options.BinarySearchTreeSize), options),
            Compare("reverse-sorted integers", DeterministicDatasets.CreateReverseSortedIntegers(options.BinarySearchTreeSize), options)
        ];
    }

    public static void WriteReport(TextWriter output, IReadOnlyList<BinaryTreeComparisonResult> results, BenchmarkOptions options)
    {
        output.WriteLine("SwiftCollab binary tree comparison");
        output.WriteLine($"Warm-up runs discarded: {options.WarmupRuns}");
        output.WriteLine($"Measured runs: {options.MeasuredRuns}");
        output.WriteLine($"Seed: {options.Seed}");
        output.WriteLine($"Tree size: {options.BinarySearchTreeSize}");
        output.WriteLine();

        foreach (var result in results)
        {
            output.WriteLine($"Dataset: {result.Dataset} ({result.Size} values)");
            output.WriteLine($"Baseline height: {result.BaselineHeight}");
            output.WriteLine($"AVL height: {result.OptimizedHeight}");
            WriteTiming(output, "Baseline insertion", result.BaselineInsertion);
            WriteTiming(output, "AVL insertion", result.OptimizedInsertion);
            WriteTiming(output, "Baseline search", result.BaselineSearch);
            WriteTiming(output, "AVL search", result.OptimizedSearch);
            output.WriteLine();
        }
    }

    private static BinaryTreeComparisonResult Compare(string datasetName, int[] values, BenchmarkOptions options)
    {
        var searchKeys = values;
        var missingKeys = values.Select(value => -value).ToArray();

        var baselineTree = BuildBaseline(values);
        var avlTree = BuildAvl(values);

        return new BinaryTreeComparisonResult
        {
            Dataset = datasetName,
            Size = values.Length,
            BaselineHeight = baselineTree.Height(),
            OptimizedHeight = avlTree.Height(),
            BaselineInsertion = StopwatchBenchmark.Measure(
                "Unbalanced BST insertion",
                datasetName,
                () => BuildBaseline(values),
                options),
            OptimizedInsertion = StopwatchBenchmark.Measure(
                "AVL insertion",
                datasetName,
                () => BuildAvl(values),
                options),
            BaselineSearch = StopwatchBenchmark.Measure(
                "Unbalanced BST search",
                datasetName,
                () => SearchBaseline(baselineTree, searchKeys, missingKeys),
                options),
            OptimizedSearch = StopwatchBenchmark.Measure(
                "AVL search",
                datasetName,
                () => SearchAvl(avlTree, searchKeys, missingKeys),
                options)
        };
    }

    private static UnbalancedBinarySearchTree BuildBaseline(int[] values)
    {
        var tree = new UnbalancedBinarySearchTree();
        foreach (var value in values)
        {
            tree.Insert(value);
        }

        return tree;
    }

    private static AvlTree BuildAvl(int[] values)
    {
        var tree = new AvlTree();
        foreach (var value in values)
        {
            tree.Insert(value);
        }

        if (!tree.SatisfiesAvlInvariants())
        {
            throw new InvalidOperationException("AVL invariants failed after insertion.");
        }

        return tree;
    }

    private static void SearchBaseline(UnbalancedBinarySearchTree tree, int[] present, int[] missing)
    {
        foreach (var value in present)
        {
            if (!tree.Search(value))
            {
                throw new InvalidOperationException($"Baseline BST search missed {value}.");
            }
        }

        foreach (var value in missing)
        {
            if (tree.Search(value))
            {
                throw new InvalidOperationException($"Baseline BST search found unexpected value {value}.");
            }
        }
    }

    private static void SearchAvl(AvlTree tree, int[] present, int[] missing)
    {
        foreach (var value in present)
        {
            if (!tree.Search(value))
            {
                throw new InvalidOperationException($"AVL search missed {value}.");
            }
        }

        foreach (var value in missing)
        {
            if (tree.Search(value))
            {
                throw new InvalidOperationException($"AVL search found unexpected value {value}.");
            }
        }
    }

    private static void WriteTiming(TextWriter output, string label, BenchmarkResult result)
    {
        output.WriteLine($"{label} median: {result.MedianMilliseconds:F3} ms");
        output.WriteLine("  runs: " + string.Join(", ", result.RunTimesMilliseconds.Select(time => time.ToString("F3"))));
    }
}
