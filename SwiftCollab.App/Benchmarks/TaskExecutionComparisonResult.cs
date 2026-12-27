namespace SwiftCollab.App.Benchmarks;

public sealed class TaskExecutionScenarioResult
{
    public required string Scenario { get; init; }

    public required string Implementation { get; init; }

    public required int CompletedTasks { get; init; }

    public required int FailedTasks { get; init; }

    public required int RetryCount { get; init; }

    public required bool Crashed { get; init; }

    public required BenchmarkResult Timing { get; init; }
}
