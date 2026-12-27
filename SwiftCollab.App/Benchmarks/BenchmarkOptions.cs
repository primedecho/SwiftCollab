namespace SwiftCollab.App.Benchmarks;

public sealed class BenchmarkOptions
{
    public int WarmupRuns { get; init; } = 8;

    public int MeasuredRuns { get; init; } = 10;

    public int BinarySearchTreeSize { get; init; } = 2_000;

    public int PriorityQueueSize { get; init; } = 1_500;

    public int BubbleSortSize { get; init; } = 2_500;

    public int TaskCount { get; init; } = 20_000;

    public int Seed { get; init; } = DeterministicDatasets.DefaultSeed;
}
