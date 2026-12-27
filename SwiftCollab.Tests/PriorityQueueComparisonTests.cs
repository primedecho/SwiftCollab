using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;
using SwiftCollab.App.Optimization;

namespace SwiftCollab.Tests;

public class PriorityQueueComparisonTests
{
    [Test]
    public void HeapQueue_MatchesBaselinePriorityOrder_OnTheSameDataset()
    {
        var requests = DeterministicDatasets.CreateApiRequests(80);
        var baseline = new ListBasedPriorityQueue();
        var heap = new HeapPriorityQueue();

        foreach (var request in requests)
        {
            baseline.Enqueue(request);
            heap.Enqueue(request);
        }

        var baselinePriorities = new List<int>();
        var heapPriorities = new List<int>();

        while (!baseline.IsEmpty)
        {
            baselinePriorities.Add(baseline.Dequeue().Priority);
        }

        while (heap.TryDequeue(out var request))
        {
            heapPriorities.Add(request!.Priority);
        }

        Assert.That(heapPriorities, Is.EqualTo(baselinePriorities));
        Assert.That(heap.SatisfiesHeapInvariants(), Is.True);
    }

    [Test]
    public void Run_ProducesEnqueueDequeueAndTotalMeasurements()
    {
        var options = new BenchmarkOptions
        {
            WarmupRuns = 1,
            MeasuredRuns = 2,
            PriorityQueueSize = 40,
            Seed = DeterministicDatasets.DefaultSeed
        };

        var results = PriorityQueueComparisonRunner.Run(options);

        Assert.That(results, Has.Count.EqualTo(2));
        Assert.That(results.All(result => result.BaselineEnqueue.RunTimesMilliseconds.Count == 2), Is.True);
        Assert.That(results.All(result => result.OptimizedDequeue.MedianMilliseconds >= 0), Is.True);
        Assert.That(results.All(result => result.OptimizedTotal.MedianMilliseconds >= 0), Is.True);
        Assert.That(results.All(result => result.OptimizedBatchEnqueue.MedianMilliseconds >= 0), Is.True);
    }
}
