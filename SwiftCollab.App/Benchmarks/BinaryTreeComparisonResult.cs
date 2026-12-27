namespace SwiftCollab.App.Benchmarks;

public sealed class BinaryTreeComparisonResult
{
    public required string Dataset { get; init; }

    public required int Size { get; init; }

    public required BenchmarkResult BaselineInsertion { get; init; }

    public required BenchmarkResult OptimizedInsertion { get; init; }

    public required BenchmarkResult BaselineSearch { get; init; }

    public required BenchmarkResult OptimizedSearch { get; init; }

    public required int BaselineHeight { get; init; }

    public required int OptimizedHeight { get; init; }
}
