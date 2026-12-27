namespace SwiftCollab.App.Optimization;

/// <summary>
/// A failure that will not succeed if the same task is retried.
/// Invalid input and names containing "Fail" use this category.
/// </summary>
public sealed class PermanentTaskException : Exception
{
    public PermanentTaskException(string message)
        : base(message)
    {
    }
}

/// <summary>
/// A temporary execution error that may succeed on a later attempt.
/// Only this category is eligible for bounded retry.
/// </summary>
public sealed class TransientTaskException : Exception
{
    public TransientTaskException(string message)
        : base(message)
    {
    }
}
