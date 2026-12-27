using SwiftCollab.App.Benchmarks;

namespace SwiftCollab.Tests;

public class TaskExecutionComparisonTests
{
    [Test]
    public void MixedTasks_OriginalCrashes_CorrectedContinues()
    {
        var options = new BenchmarkOptions
        {
            WarmupRuns = 1,
            MeasuredRuns = 2,
            TaskCount = 20
        };

        var results = TaskExecutionComparisonRunner.Run(options);
        var originalMixed = results.Single(result => result.Implementation.StartsWith("Original", StringComparison.Ordinal) && result.Scenario == "mixed failures");
        var correctedMixed = results.Single(result => result.Implementation.StartsWith("Resilient", StringComparison.Ordinal) && result.Scenario == "mixed failures");

        Assert.That(originalMixed.Crashed, Is.True);
        Assert.That(originalMixed.CompletedTasks, Is.EqualTo(2));
        Assert.That(correctedMixed.Crashed, Is.False);
        Assert.That(correctedMixed.CompletedTasks, Is.EqualTo(3));
        Assert.That(correctedMixed.FailedTasks, Is.EqualTo(4));
        Assert.That(correctedMixed.RetryCount, Is.GreaterThan(0));
    }
}
