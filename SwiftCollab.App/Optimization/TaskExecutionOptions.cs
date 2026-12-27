namespace SwiftCollab.App.Optimization;

/// <summary>
/// Retry policy for the corrected executor. MaxRetries is the number
/// of additional attempts after the first try. Permanent and invalid
/// tasks ignore this value and are never retried.
/// </summary>
public sealed class TaskExecutionOptions
{
    public int MaxRetries { get; init; } = 3;
}
