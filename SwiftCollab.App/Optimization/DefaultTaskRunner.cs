namespace SwiftCollab.App.Optimization;

/// <summary>
/// Default sequential runner used by the corrected executor.
/// "Fail" is a permanent error. "Transient" fails until the third
/// attempt so retry success can be demonstrated deterministically.
/// Any other unexpected marker can be added later without changing
/// the executor's retry policy.
/// </summary>
public sealed class DefaultTaskRunner : ITaskRunner
{
    public void Execute(string taskName, int attempt)
    {
        if (taskName.Contains("Fail", StringComparison.Ordinal))
        {
            throw new PermanentTaskException($"Task '{taskName}' failed permanently.");
        }

        if (taskName.Contains("Transient", StringComparison.Ordinal) && attempt < 3)
        {
            throw new TransientTaskException($"Task '{taskName}' failed transiently on attempt {attempt}.");
        }

        if (taskName.Contains("Crash", StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Task '{taskName}' raised an unexpected execution error.");
        }
    }
}
