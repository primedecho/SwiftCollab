namespace SwiftCollab.App.Baseline;

/// <summary>
/// Educational sequential task executor.
/// Tasks are stored in a queue and executed one after another.
/// A null task or a task whose name contains "Fail" throws immediately.
/// There is no per-task exception handling, so one failure aborts the
/// remaining queue.
/// </summary>
public sealed class TaskExecutor
{
    private readonly Queue<string?> _tasks = new();
    private readonly List<string> _executedTasks = [];

    public int PendingCount => _tasks.Count;

    public IReadOnlyList<string> ExecutedTasks => _executedTasks;

    public void Enqueue(string? task)
    {
        _tasks.Enqueue(task);
    }

    public void ExecuteAll()
    {
        while (_tasks.Count > 0)
        {
            var task = _tasks.Dequeue();
            ExecuteTask(task);
        }
    }

    private void ExecuteTask(string? task)
    {
        if (task is null)
        {
            throw new InvalidOperationException("A null task cannot be executed.");
        }

        if (task.Contains("Fail", StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Task '{task}' failed.");
        }

        _executedTasks.Add(task);
    }
}
