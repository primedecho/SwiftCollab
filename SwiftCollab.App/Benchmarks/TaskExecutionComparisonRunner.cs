using Microsoft.Extensions.Logging.Abstractions;
using SwiftCollab.App.Baseline;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.App.Benchmarks;

/// <summary>
/// Compares the original abort-on-failure executor with the corrected
/// resilient executor under the same task lists.
/// </summary>
public static class TaskExecutionComparisonRunner
{
    public static IReadOnlyList<TaskExecutionScenarioResult> Run(BenchmarkOptions? options = null)
    {
        options ??= new BenchmarkOptions();
        var successful = DeterministicDatasets.CreateSuccessfulTasks(options.TaskCount);
        var mixed = CreateMixedTasks();

        return
        [
            MeasureOriginal("successful tasks", successful, options),
            MeasureCorrected("successful tasks", successful, options),
            MeasureOriginal("mixed failures", mixed, options),
            MeasureCorrected("mixed failures", mixed, options)
        ];
    }

    public static void WriteReport(TextWriter output, IReadOnlyList<TaskExecutionScenarioResult> results, BenchmarkOptions options)
    {
        output.WriteLine("SwiftCollab task execution comparison");
        output.WriteLine($"Warm-up runs discarded: {options.WarmupRuns}");
        output.WriteLine($"Measured runs: {options.MeasuredRuns}");
        output.WriteLine();

        foreach (var result in results)
        {
            output.WriteLine($"{result.Implementation} / {result.Scenario}");
            output.WriteLine($"Completed: {result.CompletedTasks}");
            output.WriteLine($"Failed: {result.FailedTasks}");
            output.WriteLine($"Retries: {result.RetryCount}");
            output.WriteLine($"Crashed: {result.Crashed}");
            output.WriteLine($"Median time: {result.Timing.MedianMilliseconds:F3} ms");
            output.WriteLine("  runs: " + string.Join(", ", result.Timing.RunTimesMilliseconds.Select(time => time.ToString("F3"))));
            output.WriteLine();
        }
    }

    public static string?[] CreateMixedTasks()
    {
        return
        [
            "LoadWorkspace",
            "Transient-sync",
            "Fail-publish",
            null,
            "Crash-notify",
            "PublishDigest",
            "Transient-retry-limit"
        ];
    }

    private static TaskExecutionScenarioResult MeasureOriginal(string scenario, string?[] tasks, BenchmarkOptions options)
    {
        var snapshot = RunOriginal(tasks);
        var timing = StopwatchBenchmark.Measure(
            "Original TaskExecutor",
            scenario,
            () => RunOriginal(tasks),
            options);

        return new TaskExecutionScenarioResult
        {
            Scenario = scenario,
            Implementation = "Original TaskExecutor",
            CompletedTasks = snapshot.Completed,
            FailedTasks = snapshot.Failed,
            RetryCount = 0,
            Crashed = snapshot.Crashed,
            Timing = timing
        };
    }

    private static TaskExecutionScenarioResult MeasureCorrected(string scenario, string?[] tasks, BenchmarkOptions options)
    {
        var snapshot = RunCorrected(tasks);
        var timing = StopwatchBenchmark.Measure(
            "Resilient TaskExecutor",
            scenario,
            () => RunCorrected(tasks),
            options);

        return new TaskExecutionScenarioResult
        {
            Scenario = scenario,
            Implementation = "Resilient TaskExecutor",
            CompletedTasks = snapshot.Completed,
            FailedTasks = snapshot.Failed,
            RetryCount = snapshot.Retries,
            Crashed = false,
            Timing = timing
        };
    }

    private static (int Completed, int Failed, bool Crashed) RunOriginal(string?[] tasks)
    {
        var executor = new TaskExecutor();
        foreach (var task in tasks)
        {
            executor.Enqueue(task);
        }

        try
        {
            executor.ExecuteAll();
            return (executor.ExecutedTasks.Count, 0, false);
        }
        catch (Exception)
        {
            return (executor.ExecutedTasks.Count, 1, true);
        }
    }

    private static (int Completed, int Failed, int Retries) RunCorrected(string?[] tasks)
    {
        var runner = new ComparisonTaskRunner();
        var executor = new ResilientTaskExecutor(
            runner,
            NullLogger<ResilientTaskExecutor>.Instance,
            new TaskExecutionOptions { MaxRetries = 3 });

        foreach (var task in tasks)
        {
            executor.TryAdd(task);
        }

        var report = executor.ExecuteAll();
        return (report.CompletedCount, report.FailedCount + report.RejectedCount, report.RetryCount);
    }

    /// <summary>
    /// Deterministic runner for the mixed comparison. Transient-sync
    /// succeeds on the second attempt. Transient-retry-limit never succeeds.
    /// </summary>
    private sealed class ComparisonTaskRunner : ITaskRunner
    {
        public void Execute(string taskName, int attempt)
        {
            if (taskName.Contains("Fail", StringComparison.Ordinal))
            {
                throw new PermanentTaskException($"Task '{taskName}' failed permanently.");
            }

            if (taskName == "Transient-sync" && attempt < 2)
            {
                throw new TransientTaskException($"Task '{taskName}' failed transiently.");
            }

            if (taskName == "Transient-retry-limit")
            {
                throw new TransientTaskException($"Task '{taskName}' failed transiently.");
            }

            if (taskName.Contains("Crash", StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Task '{taskName}' crashed.");
            }
        }
    }
}
