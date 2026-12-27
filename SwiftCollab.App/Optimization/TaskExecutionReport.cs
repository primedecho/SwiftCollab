namespace SwiftCollab.App.Optimization;

public sealed class TaskExecutionReport
{
    public required IReadOnlyList<string> SucceededTasks { get; init; }

    public required IReadOnlyList<string> FailedTasks { get; init; }

    public required int CompletedCount { get; init; }

    public required int FailedCount { get; init; }

    public required int RetryCount { get; init; }

    public required int RejectedCount { get; init; }

    public required TimeSpan ExecutionTime { get; init; }
}
