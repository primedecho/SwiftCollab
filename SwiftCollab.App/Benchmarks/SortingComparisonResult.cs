namespace SwiftCollab.App.Benchmarks;

public sealed class SortingComparisonResult
{
    public required string Dataset { get; init; }

    public required int Size { get; init; }

    public required BenchmarkResult BubbleSort { get; init; }

    public required BenchmarkResult SequentialMergeSort { get; init; }

    public required BenchmarkResult ParallelMergeSort { get; init; }
}
