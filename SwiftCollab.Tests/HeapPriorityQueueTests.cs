using System.Collections.Concurrent;
using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.Tests;

public class HeapPriorityQueueTests
{
    [Test]
    public void Dequeue_ReturnsLowerPriorityNumbersFirst()
    {
        var queue = new HeapPriorityQueue();
        queue.Enqueue(new ApiRequest("/api/reports", 5));
        queue.Enqueue(new ApiRequest("/api/health", 1));
        queue.Enqueue(new ApiRequest("/api/users", 3));

        Assert.That(queue.Peek().Endpoint, Is.EqualTo("/api/health"));
        Assert.That(queue.Dequeue().Endpoint, Is.EqualTo("/api/health"));
        Assert.That(queue.Dequeue().Endpoint, Is.EqualTo("/api/users"));
        Assert.That(queue.Dequeue().Endpoint, Is.EqualTo("/api/reports"));
        Assert.That(queue.Count, Is.EqualTo(0));
        Assert.That(queue.SatisfiesHeapInvariants(), Is.True);
    }

    [Test]
    public void EqualPriorities_PreserveInsertionOrder()
    {
        var queue = new HeapPriorityQueue();
        queue.Enqueue(new ApiRequest("/api/first", 2));
        queue.Enqueue(new ApiRequest("/api/urgent", 1));
        queue.Enqueue(new ApiRequest("/api/second", 2));
        queue.Enqueue(new ApiRequest("/api/third", 2));

        Assert.That(
            DrainEndpoints(queue),
            Is.EqualTo(new[] { "/api/urgent", "/api/first", "/api/second", "/api/third" }));
    }

    [Test]
    public void EmptyQueue_PeekAndDequeueFailSafely()
    {
        var queue = new HeapPriorityQueue();

        Assert.That(queue.Count, Is.EqualTo(0));
        Assert.That(queue.IsEmpty, Is.True);
        Assert.That(queue.TryPeek(out var peeked), Is.False);
        Assert.That(peeked, Is.Null);
        Assert.That(queue.TryDequeue(out var dequeued), Is.False);
        Assert.That(dequeued, Is.Null);
        Assert.That(() => queue.Peek(), Throws.InvalidOperationException);
        Assert.That(() => queue.Dequeue(), Throws.InvalidOperationException);
    }

    [Test]
    public void EnqueueRange_EmptyBatch_LeavesQueueUnchanged()
    {
        var queue = new HeapPriorityQueue();
        queue.EnqueueRange([]);

        Assert.That(queue.Count, Is.EqualTo(0));
        Assert.That(queue.IsEmpty, Is.True);
        Assert.That(queue.SatisfiesHeapInvariants(), Is.True);
    }

    [Test]
    public void EnqueueRange_BuildsHeapAndPreservesEqualPriorityOrder()
    {
        var queue = new HeapPriorityQueue();
        queue.Enqueue(new ApiRequest("/api/existing", 4));
        queue.EnqueueRange(
        [
            new ApiRequest("/api/reports", 5),
            new ApiRequest("/api/health", 1),
            new ApiRequest("/api/audit", 1),
            new ApiRequest("/api/users", 3)
        ]);

        Assert.That(queue.Count, Is.EqualTo(5));
        Assert.That(queue.SatisfiesHeapInvariants(), Is.True);
        Assert.That(
            DrainEndpoints(queue),
            Is.EqualTo(new[] { "/api/health", "/api/audit", "/api/users", "/api/existing", "/api/reports" }));
    }

    [Test]
    public void ConcurrentBatchEnqueue_KeepsEveryRequestAndHeapOrder()
    {
        var queue = new HeapPriorityQueue();

        Parallel.For(0, 4, producer =>
        {
            var batch = Enumerable.Range(0, 100)
                .Select(index => new ApiRequest($"/api/b{producer}/{index}", (index % 7) + 1))
                .ToArray();
            queue.EnqueueRange(batch);
        });

        Assert.That(queue.Count, Is.EqualTo(400));
        Assert.That(queue.SatisfiesHeapInvariants(), Is.True);

        var previous = int.MinValue;
        var endpoints = new HashSet<string>();
        while (queue.TryDequeue(out var request))
        {
            Assert.That(request!.Priority, Is.GreaterThanOrEqualTo(previous));
            previous = request.Priority;
            endpoints.Add(request.Endpoint);
        }

        Assert.That(endpoints, Has.Count.EqualTo(400));
    }

    [Test]
    public void ConcurrentProducers_EnqueueEveryRequestWithoutLoss()
    {
        const int producerCount = 4;
        const int requestsPerProducer = 250;
        var queue = new HeapPriorityQueue();

        Parallel.For(0, producerCount, producer =>
        {
            for (var index = 0; index < requestsPerProducer; index++)
            {
                var priority = (index % 10) + 1;
                queue.Enqueue(new ApiRequest($"/api/p{producer}/{index}", priority));
            }
        });

        Assert.That(queue.Count, Is.EqualTo(producerCount * requestsPerProducer));
        Assert.That(queue.SatisfiesHeapInvariants(), Is.True);

        var endpoints = DrainEndpoints(queue);
        Assert.That(endpoints, Has.Count.EqualTo(producerCount * requestsPerProducer));
        Assert.That(endpoints.Distinct().Count(), Is.EqualTo(endpoints.Count));
    }

    [Test]
    public void ConcurrentConsumers_DequeueEveryRequestExactlyOnce()
    {
        const int requestCount = 1_000;
        var queue = new HeapPriorityQueue();
        var requests = DeterministicDatasets.CreateApiRequests(requestCount);
        queue.EnqueueRange(requests);

        var dequeued = new ConcurrentBag<string>();
        Parallel.For(0, 4, _ =>
        {
            while (queue.TryDequeue(out var request))
            {
                dequeued.Add(request!.Endpoint);
            }
        });

        Assert.That(queue.Count, Is.EqualTo(0));
        Assert.That(dequeued, Has.Count.EqualTo(requestCount));
        Assert.That(dequeued.Distinct().Count(), Is.EqualTo(requestCount));
        Assert.That(dequeued, Is.EquivalentTo(requests.Select(request => request.Endpoint)));
    }

    [Test]
    public void ConcurrentProducersAndConsumers_DoNotDropOrDuplicateRequests()
    {
        const int producerCount = 3;
        const int requestsPerProducer = 200;
        var queue = new HeapPriorityQueue();
        var dequeued = new ConcurrentBag<string>();
        using var producersDone = new CountdownEvent(producerCount);

        var consumers = Enumerable.Range(0, 3).Select(_ => Task.Run(() =>
        {
            while (!producersDone.IsSet || !queue.IsEmpty)
            {
                if (queue.TryDequeue(out var request))
                {
                    dequeued.Add(request!.Endpoint);
                }
                else
                {
                    Thread.Sleep(1);
                }
            }
        })).ToArray();

        var producers = Enumerable.Range(0, producerCount).Select(producer => Task.Run(() =>
        {
            try
            {
                for (var index = 0; index < requestsPerProducer; index++)
                {
                    queue.Enqueue(new ApiRequest($"/api/c{producer}/{index}", (index % 5) + 1));
                }
            }
            finally
            {
                producersDone.Signal();
            }
        })).ToArray();

        Task.WaitAll(producers);
        Task.WaitAll(consumers);

        var expectedCount = producerCount * requestsPerProducer;
        Assert.That(dequeued, Has.Count.EqualTo(expectedCount));
        Assert.That(dequeued.Distinct().Count(), Is.EqualTo(expectedCount));
        Assert.That(queue.Count, Is.EqualTo(0));
    }

    [Test]
    public void LargeWorkload_DequeuesInPriorityThenArrivalOrder()
    {
        var requests = DeterministicDatasets.CreateApiRequests(5_000);
        var queue = new HeapPriorityQueue();
        queue.EnqueueRange(requests);

        Assert.That(queue.Count, Is.EqualTo(requests.Length));
        Assert.That(queue.SatisfiesHeapInvariants(), Is.True);

        var dequeued = new List<ApiRequest>(requests.Length);
        while (queue.TryDequeue(out var request))
        {
            dequeued.Add(request!);
        }

        var expected = requests
            .Select((request, index) => (request, index))
            .OrderBy(item => item.request.Priority)
            .ThenBy(item => item.index)
            .Select(item => item.request.Endpoint)
            .ToArray();

        Assert.That(dequeued.Select(request => request.Endpoint), Is.EqualTo(expected));
    }

    private static List<string> DrainEndpoints(HeapPriorityQueue queue)
    {
        var endpoints = new List<string>();
        while (queue.TryDequeue(out var request))
        {
            endpoints.Add(request!.Endpoint);
        }

        return endpoints;
    }
}
