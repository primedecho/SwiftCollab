using SwiftCollab.App.Baseline;

namespace SwiftCollab.Tests;

public class TaskExecutorTests
{
    [Test]
    public void ExecuteAll_RunsTasksSequentially()
    {
        var executor = new TaskExecutor();
        executor.Enqueue("LoadWorkspace");
        executor.Enqueue("SyncMembers");
        executor.Enqueue("PublishDigest");

        executor.ExecuteAll();

        Assert.That(executor.ExecutedTasks, Is.EqualTo(new[] { "LoadWorkspace", "SyncMembers", "PublishDigest" }));
        Assert.That(executor.PendingCount, Is.EqualTo(0));
    }

    [Test]
    public void ExecuteAll_NullTask_ThrowsAndStops()
    {
        var executor = new TaskExecutor();
        executor.Enqueue("LoadWorkspace");
        executor.Enqueue(null);
        executor.Enqueue("PublishDigest");

        Assert.That(() => executor.ExecuteAll(), Throws.InvalidOperationException);
        Assert.That(executor.ExecutedTasks, Is.EqualTo(new[] { "LoadWorkspace" }));
        Assert.That(executor.PendingCount, Is.EqualTo(1));
    }

    [Test]
    public void ExecuteAll_TaskContainingFail_ThrowsAndStops()
    {
        var executor = new TaskExecutor();
        executor.Enqueue("LoadWorkspace");
        executor.Enqueue("Fail-publish");
        executor.Enqueue("NotifyTeam");

        var exception = Assert.Throws<InvalidOperationException>(() => executor.ExecuteAll());

        Assert.That(exception!.Message, Does.Contain("Fail-publish"));
        Assert.That(executor.ExecutedTasks, Is.EqualTo(new[] { "LoadWorkspace" }));
        Assert.That(executor.PendingCount, Is.EqualTo(1));
    }
}
