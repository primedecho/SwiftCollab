using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace SwiftCollab.App.Optimization;

/// <summary>
/// Corrected sequential task executor.
/// The original executor threw on the first null or failing task and
/// abandoned the rest of the queue. This version validates input,
/// isolates each task, retries only transient errors, and continues
/// with the remaining tasks after a failure.
/// </summary>
public sealed class ResilientTaskExecutor
{
    private readonly Queue<string> _tasks = new();
    private readonly ITaskRunner _runner;
    private readonly ILogger<ResilientTaskExecutor> _logger;
    private readonly TaskExecutionOptions _options;
    private int _rejectedCount;

    public ResilientTaskExecutor(
        ITaskRunner? runner = null,
        ILogger<ResilientTaskExecutor>? logger = null,
        TaskExecutionOptions? options = null)
    {
        _runner = runner ?? new DefaultTaskRunner();
        _logger = logger ?? NullLogger<ResilientTaskExecutor>.Instance;
        _options = options ?? new TaskExecutionOptions();

        if (_options.MaxRetries < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "MaxRetries cannot be negative.");
        }
    }

    public int PendingCount => _tasks.Count;

    public int RejectedCount => _rejectedCount;

    /// <summary>
    /// Validates a task before it enters the queue. Null, empty and
    /// whitespace names are rejected immediately and never executed.
    /// </summary>
    public bool TryAdd(string? task)
    {
        if (!IsValidTaskName(task))
        {
            _rejectedCount++;
            _logger.LogWarning("Rejected invalid task input: {TaskName}", task ?? "<null>");
            return false;
        }

        _tasks.Enqueue(task!);
        _logger.LogDebug("Queued task {TaskName}", task);
        return true;
    }

    public void Add(string? task)
    {
        if (!TryAdd(task))
        {
            throw new ArgumentException("Task name must be a non-empty string.", nameof(task));
        }
    }

    /// <summary>
    /// Processes the queue sequentially. Each task is isolated so one
    /// failure cannot crash the executor or skip later tasks.
    /// An empty queue returns a zeroed report instead of throwing.
    /// </summary>
    public TaskExecutionReport ExecuteAll()
    {
        var succeeded = new List<string>();
        var failed = new List<string>();
        var retryCount = 0;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Starting sequential execution of {PendingCount} queued tasks", _tasks.Count);

        while (_tasks.Count > 0)
        {
            var task = _tasks.Dequeue();

            // Defensive check: even though TryAdd rejects invalid names,
            // execution still validates in case a task is empty after dequeue.
            if (!IsValidTaskName(task))
            {
                failed.Add(task ?? "<null>");
                _logger.LogError("Skipped invalid task during execution: {TaskName}", task ?? "<null>");
                continue;
            }

            if (TryExecuteWithRetry(task, ref retryCount))
            {
                succeeded.Add(task);
                _logger.LogInformation("Task {TaskName} completed successfully", task);
            }
            else
            {
                failed.Add(task);
            }
        }

        stopwatch.Stop();

        var report = new TaskExecutionReport
        {
            SucceededTasks = succeeded,
            FailedTasks = failed,
            CompletedCount = succeeded.Count,
            FailedCount = failed.Count,
            RetryCount = retryCount,
            RejectedCount = _rejectedCount,
            ExecutionTime = stopwatch.Elapsed
        };

        _logger.LogInformation(
            "Finished execution. Completed={CompletedCount}, Failed={FailedCount}, Retries={RetryCount}, Rejected={RejectedCount}",
            report.CompletedCount,
            report.FailedCount,
            report.RetryCount,
            report.RejectedCount);

        return report;
    }

    private bool TryExecuteWithRetry(string task, ref int retryCount)
    {
        var maxAttempts = _options.MaxRetries + 1;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                _runner.Execute(task, attempt);
                return true;
            }
            catch (TransientTaskException exception) when (attempt < maxAttempts)
            {
                retryCount++;
                _logger.LogWarning(
                    exception,
                    "Transient failure for {TaskName} on attempt {Attempt}. Retrying.",
                    task,
                    attempt);
            }
            catch (TransientTaskException exception)
            {
                _logger.LogError(
                    exception,
                    "Transient failure for {TaskName} reached the retry limit of {MaxRetries}.",
                    task,
                    _options.MaxRetries);
                return false;
            }
            catch (PermanentTaskException exception)
            {
                // Permanent failures, including names that contain "Fail",
                // are not retried.
                _logger.LogError(exception, "Permanent failure for {TaskName}. The task will not be retried.", task);
                return false;
            }
            catch (Exception exception)
            {
                // Unexpected errors are treated as non-retriable so a
                // crashing task cannot loop forever.
                _logger.LogError(exception, "Unexpected failure for {TaskName}. Remaining tasks will continue.", task);
                return false;
            }
        }

        return false;
    }

    private static bool IsValidTaskName(string? task)
    {
        return !string.IsNullOrWhiteSpace(task);
    }
}
