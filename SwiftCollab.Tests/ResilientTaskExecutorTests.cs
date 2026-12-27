using Microsoft.Extensions.Logging.Abstractions;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.Tests;

public class ResilientTaskExecutorTests
{
    [Test]
    public void ExecuteAll_RunsSuccessfulTasks()
    {
        var executor = CreateExecutor(new ScriptedTaskRunner());
        executor.Add("LoadWorkspace");
        executor.Add("SyncMembers");
        executor.Add("PublishDigest");

        var report = executor.ExecuteAll();

        Assert.That(report.SucceededTasks, Is.EqualTo(new[] { "LoadWorkspace", "SyncMembers", "PublishDigest" }));
        Assert.That(report.CompletedCount, Is.EqualTo(3));
        Assert.That(report.FailedCount, Is.EqualTo(0));
        Assert.That(report.RetryCount, Is.EqualTo(0));
    }

    [Test]
    public void TryAdd_RejectsNullAndEmptyInput()
    {
        var executor = CreateExecutor(new ScriptedTaskRunner());

        Assert.That(executor.TryAdd(null), Is.False);
        Assert.That(executor.TryAdd(""), Is.False);
        Assert.That(executor.TryAdd("   "), Is.False);
        Assert.That(executor.PendingCount, Is.EqualTo(0));
        Assert.That(executor.RejectedCount, Is.EqualTo(3));
        Assert.That(() => executor.Add(null), Throws.ArgumentException);
        Assert.That(() => executor.Add(""), Throws.ArgumentException);
    }

    [Test]
    public void ExecuteAll_PermanentFailure_DoesNotRetry()
    {
        var runner = new ScriptedTaskRunner();
        runner.FailPermanently("Fail-publish");
        var executor = CreateExecutor(runner);
        executor.Add("Fail-publish");

        var report = executor.ExecuteAll();

        Assert.That(report.CompletedCount, Is.EqualTo(0));
        Assert.That(report.FailedCount, Is.EqualTo(1));
        Assert.That(report.RetryCount, Is.EqualTo(0));
        Assert.That(runner.Attempts["Fail-publish"], Is.EqualTo(1));
    }

    [Test]
    public void ExecuteAll_TransientFailureThenSuccess_RetriesAndCompletes()
    {
        var runner = new ScriptedTaskRunner();
        runner.FailTransiently("Transient-sync", failuresBeforeSuccess: 2);
        var executor = CreateExecutor(runner, maxRetries: 3);
        executor.Add("Transient-sync");

        var report = executor.ExecuteAll();

        Assert.That(report.CompletedCount, Is.EqualTo(1));
        Assert.That(report.FailedCount, Is.EqualTo(0));
        Assert.That(report.RetryCount, Is.EqualTo(2));
        Assert.That(runner.Attempts["Transient-sync"], Is.EqualTo(3));
    }

    [Test]
    public void ExecuteAll_RetryLimitReached_MarksTaskFailed()
    {
        var runner = new ScriptedTaskRunner();
        runner.FailTransiently("Transient-always", failuresBeforeSuccess: 10);
        var executor = CreateExecutor(runner, maxRetries: 2);
        executor.Add("Transient-always");

        var report = executor.ExecuteAll();

        Assert.That(report.CompletedCount, Is.EqualTo(0));
        Assert.That(report.FailedCount, Is.EqualTo(1));
        Assert.That(report.RetryCount, Is.EqualTo(2));
        Assert.That(runner.Attempts["Transient-always"], Is.EqualTo(3));
    }

    [Test]
    public void ExecuteAll_ContinuesAfterFailure()
    {
        var runner = new ScriptedTaskRunner();
        runner.FailPermanently("Fail-publish");
        runner.Crash("Crash-notify");
        var executor = CreateExecutor(runner);
        executor.Add("LoadWorkspace");
        executor.Add("Fail-publish");
        executor.Add("Crash-notify");
        executor.Add("PublishDigest");

        var report = executor.ExecuteAll();

        Assert.That(report.SucceededTasks, Is.EqualTo(new[] { "LoadWorkspace", "PublishDigest" }));
        Assert.That(report.FailedTasks, Is.EqualTo(new[] { "Fail-publish", "Crash-notify" }));
        Assert.That(report.CompletedCount, Is.EqualTo(2));
        Assert.That(report.FailedCount, Is.EqualTo(2));
        Assert.That(executor.PendingCount, Is.EqualTo(0));
    }

    [Test]
    public void ExecuteAll_ReportsAccurateSuccessAndFailureCounts()
    {
        var runner = new ScriptedTaskRunner();
        runner.FailPermanently("Fail-one");
        runner.FailTransiently("Transient-ok", failuresBeforeSuccess: 1);
        var executor = CreateExecutor(runner, maxRetries: 3);
        executor.TryAdd(null);
        executor.Add("First");
        executor.Add("Fail-one");
        executor.Add("Transient-ok");
        executor.Add("Last");

        var report = executor.ExecuteAll();

        Assert.That(report.CompletedCount, Is.EqualTo(3));
        Assert.That(report.FailedCount, Is.EqualTo(1));
        Assert.That(report.RejectedCount, Is.EqualTo(1));
        Assert.That(report.RetryCount, Is.EqualTo(1));
    }

    [Test]
    public void ExecuteAll_ZeroRetries_DoesNotRetryTransientFailure()
    {
        var executor = new ResilientTaskExecutor(
            new DefaultTaskRunner(),
            NullLogger<ResilientTaskExecutor>.Instance,
            new TaskExecutionOptions { MaxRetries = 0 });
        executor.Add("Transient-sync");
        executor.Add("PublishDigest");

        var report = executor.ExecuteAll();

        Assert.That(report.FailedTasks, Is.EqualTo(new[] { "Transient-sync" }));
        Assert.That(report.SucceededTasks, Is.EqualTo(new[] { "PublishDigest" }));
        Assert.That(report.RetryCount, Is.EqualTo(0));
    }

    [Test]
    public void DefaultTaskRunner_RetriesTransientFailureAndContinuesAfterCrash()
    {
        var executor = new ResilientTaskExecutor(
            new DefaultTaskRunner(),
            NullLogger<ResilientTaskExecutor>.Instance,
            new TaskExecutionOptions { MaxRetries = 3 });
        executor.TryAdd(null);
        executor.Add("LoadWorkspace");
        executor.Add("Transient-sync");
        executor.Add("Fail-publish");
        executor.Add("Crash-notify");
        executor.Add("PublishDigest");

        var report = executor.ExecuteAll();

        Assert.That(report.SucceededTasks, Is.EqualTo(new[] { "LoadWorkspace", "Transient-sync", "PublishDigest" }));
        Assert.That(report.FailedTasks, Is.EqualTo(new[] { "Fail-publish", "Crash-notify" }));
        Assert.That(report.RejectedCount, Is.EqualTo(1));
        Assert.That(report.RetryCount, Is.EqualTo(2));
    }

    [Test]
    public void Constructor_RejectsNegativeRetryLimit()
    {
        Assert.That(
            () => new ResilientTaskExecutor(options: new TaskExecutionOptions { MaxRetries = -1 }),
            Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void ExecuteAll_EmptyQueue_ReturnsZeroedReport()
    {
        var executor = CreateExecutor(new ScriptedTaskRunner());

        var report = executor.ExecuteAll();

        Assert.That(report.CompletedCount, Is.EqualTo(0));
        Assert.That(report.FailedCount, Is.EqualTo(0));
        Assert.That(report.RetryCount, Is.EqualTo(0));
        Assert.That(report.SucceededTasks, Is.Empty);
        Assert.That(report.FailedTasks, Is.Empty);
    }

    private static ResilientTaskExecutor CreateExecutor(ITaskRunner runner, int maxRetries = 3)
    {
        return new ResilientTaskExecutor(
            runner,
            NullLogger<ResilientTaskExecutor>.Instance,
            new TaskExecutionOptions { MaxRetries = maxRetries });
    }

    private sealed class ScriptedTaskRunner : ITaskRunner
    {
        private readonly Dictionary<string, int> _transientFailures = new(StringComparer.Ordinal);
        private readonly HashSet<string> _permanentFailures = new(StringComparer.Ordinal);
        private readonly HashSet<string> _crashes = new(StringComparer.Ordinal);

        public Dictionary<string, int> Attempts { get; } = new(StringComparer.Ordinal);

        public void FailPermanently(string task) => _permanentFailures.Add(task);

        public void FailTransiently(string task, int failuresBeforeSuccess) => _transientFailures[task] = failuresBeforeSuccess;

        public void Crash(string task) => _crashes.Add(task);

        public void Execute(string taskName, int attempt)
        {
            Attempts[taskName] = Attempts.GetValueOrDefault(taskName) + 1;

            if (_permanentFailures.Contains(taskName))
            {
                throw new PermanentTaskException($"Permanent failure for {taskName}.");
            }

            if (_crashes.Contains(taskName))
            {
                throw new InvalidOperationException($"Unexpected failure for {taskName}.");
            }

            if (_transientFailures.TryGetValue(taskName, out var remaining) && attempt <= remaining)
            {
                throw new TransientTaskException($"Transient failure for {taskName}.");
            }
        }
    }
}
