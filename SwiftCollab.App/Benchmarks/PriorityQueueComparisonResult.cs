namespace SwiftCollab.App.Benchmarks;

public sealed class PriorityQueueComparisonResult
{
    public required string Dataset { get; init; }

    public required int Size { get; init; }

    public required BenchmarkResult BaselineEnqueue { get; init; }

    public required BenchmarkResult OptimizedEnqueue { get; init; }

    public required BenchmarkResult BaselineDequeue { get; init; }

    public required BenchmarkResult OptimizedDequeue { get; init; }

    public required BenchmarkResult BaselineTotal { get; init; }

    public required BenchmarkResult OptimizedTotal { get; init; }

    public required BenchmarkResult OptimizedBatchEnqueue { get; init; }
}
