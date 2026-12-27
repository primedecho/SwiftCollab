using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;

namespace SwiftCollab.Tests;

public class ListBasedPriorityQueueTests
{
    [Test]
    public void Dequeue_ReturnsLowerPriorityNumbersFirst()
    {
        var queue = new ListBasedPriorityQueue();
        queue.Enqueue(new ApiRequest("/api/reports", 5));
        queue.Enqueue(new ApiRequest("/api/health", 1));
        queue.Enqueue(new ApiRequest("/api/users", 3));

        Assert.That(queue.Dequeue().Endpoint, Is.EqualTo("/api/health"));
        Assert.That(queue.Dequeue().Endpoint, Is.EqualTo("/api/users"));
        Assert.That(queue.Dequeue().Endpoint, Is.EqualTo("/api/reports"));
        Assert.That(queue.IsEmpty, Is.True);
    }

    [Test]
    public void Enqueue_SortsTheEntireListAfterEveryInsertion()
    {
        var queue = new ListBasedPriorityQueue();
        queue.Enqueue(new ApiRequest("/api/a", 4));
        queue.Enqueue(new ApiRequest("/api/b", 2));
        queue.Enqueue(new ApiRequest("/api/c", 3));

        Assert.That(
            queue.Snapshot().Select(request => request.Priority),
            Is.EqualTo(new[] { 2, 3, 4 }));
    }

    [Test]
    public void Dequeue_OnEmptyQueue_Throws()
    {
        var queue = new ListBasedPriorityQueue();

        Assert.That(() => queue.Dequeue(), Throws.InvalidOperationException);
    }

    [Test]
    public void DeterministicRequests_DequeueInNonDecreasingPriorityOrder()
    {
        var requests = DeterministicDatasets.CreateApiRequests(40);
        var queue = new ListBasedPriorityQueue();

        foreach (var request in requests)
        {
            queue.Enqueue(request);
        }

        var previous = int.MinValue;
        while (!queue.IsEmpty)
        {
            var next = queue.Dequeue();
            Assert.That(next.Priority, Is.GreaterThanOrEqualTo(previous));
            previous = next.Priority;
        }
    }
}
