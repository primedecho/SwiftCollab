using SwiftCollab.App.Benchmarks;

namespace SwiftCollab.Tests;

public class DeterministicDatasetsTests
{
    [Test]
    public void CreateShuffledIntegers_WithSameSeed_IsReproducible()
    {
        var first = DeterministicDatasets.CreateShuffledIntegers(50, 20261227);
        var second = DeterministicDatasets.CreateShuffledIntegers(50, 20261227);

        Assert.That(second, Is.EqualTo(first));
        Assert.That(first, Is.Not.EqualTo(DeterministicDatasets.CreateSortedIntegers(50)));
    }

    [Test]
    public void CreateApiRequests_WithSameSeed_IsReproducible()
    {
        var first = DeterministicDatasets.CreateApiRequests(20, 20261227);
        var second = DeterministicDatasets.CreateApiRequests(20, 20261227);

        Assert.That(
            second.Select(request => (request.Endpoint, request.Priority)),
            Is.EqualTo(first.Select(request => (request.Endpoint, request.Priority))));
        Assert.That(first.All(request => request.Priority is >= 1 and <= 10), Is.True);
    }

    [Test]
    public void CreateSuccessfulTasks_AreDeterministicAndNonNull()
    {
        var tasks = DeterministicDatasets.CreateSuccessfulTasks(4);

        Assert.That(tasks, Is.EqualTo(new string?[] { "Process-00001", "Process-00002", "Process-00003", "Process-00004" }));
    }
}
