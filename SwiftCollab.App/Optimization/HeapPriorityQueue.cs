using SwiftCollab.App.Baseline;

namespace SwiftCollab.App.Optimization;

/// <summary>
/// Thread-safe binary min-heap for API requests.
/// Lower <see cref="ApiRequest.Priority"/> values leave the queue first.
/// Equal priorities keep insertion order through a sequence number.
/// Every public operation takes the same lock, so concurrent enqueue
/// and dequeue cannot observe a half-updated heap.
/// </summary>
public sealed class HeapPriorityQueue
{
    private readonly object _sync = new();
    private readonly List<HeapEntry> _heap = [];
    private long _nextSequence;

    public int Count
    {
        get
        {
            lock (_sync)
            {
                return _heap.Count;
            }
        }
    }

    public bool IsEmpty => Count == 0;

    /// <summary>
    /// Adds one request and restores the heap by sifting the new leaf up.
    /// Worst-case heap work is O(log n) because the path to the root has
    /// height floor(log2 n).
    /// </summary>
    public void Enqueue(ApiRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        lock (_sync)
        {
            EnqueueUnlocked(request);
        }
    }

    /// <summary>
    /// Adds many requests, then builds the heap from the bottom up.
    /// Floyd heap construction is O(n) and is cheaper than inserting
    /// each request separately when the batch is large.
    /// Sequence numbers are assigned in the order the requests appear
    /// in <paramref name="requests"/>.
    /// </summary>
    public void EnqueueRange(IEnumerable<ApiRequest> requests)
    {
        ArgumentNullException.ThrowIfNull(requests);

        var batch = requests as IReadOnlyList<ApiRequest> ?? requests.ToArray();
        foreach (var request in batch)
        {
            ArgumentNullException.ThrowIfNull(request);
        }

        if (batch.Count == 0)
        {
            return;
        }

        lock (_sync)
        {
            foreach (var request in batch)
            {
                _heap.Add(CreateEntry(request));
            }

            HeapifyUnlocked();
        }
    }

    /// <summary>
    /// Removes the root, moves the last leaf into its place, and sifts
    /// that leaf down. Worst-case heap work is O(log n).
    /// </summary>
    public ApiRequest Dequeue()
    {
        lock (_sync)
        {
            if (!TryDequeueUnlocked(out var request) || request is null)
            {
                throw new InvalidOperationException("The priority queue is empty.");
            }

            return request;
        }
    }

    public bool TryDequeue(out ApiRequest? request)
    {
        lock (_sync)
        {
            return TryDequeueUnlocked(out request);
        }
    }

    /// <summary>
    /// Returns the next request without removing it. The minimum is
    /// always stored at index 0, so peek is O(1).
    /// </summary>
    public ApiRequest Peek()
    {
        lock (_sync)
        {
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("The priority queue is empty.");
            }

            return _heap[0].Request;
        }
    }

    public bool TryPeek(out ApiRequest? request)
    {
        lock (_sync)
        {
            if (_heap.Count == 0)
            {
                request = null;
                return false;
            }

            request = _heap[0].Request;
            return true;
        }
    }

    public bool SatisfiesHeapInvariants()
    {
        lock (_sync)
        {
            for (var index = 0; index < _heap.Count; index++)
            {
                var left = (index * 2) + 1;
                var right = left + 1;

                if (left < _heap.Count && Compare(_heap[index], _heap[left]) > 0)
                {
                    return false;
                }

                if (right < _heap.Count && Compare(_heap[index], _heap[right]) > 0)
                {
                    return false;
                }
            }

            return true;
        }
    }

    private void EnqueueUnlocked(ApiRequest request)
    {
        _heap.Add(CreateEntry(request));
        SiftUpUnlocked(_heap.Count - 1);
    }

    private bool TryDequeueUnlocked(out ApiRequest? request)
    {
        if (_heap.Count == 0)
        {
            request = null;
            return false;
        }

        request = _heap[0].Request;
        var lastIndex = _heap.Count - 1;
        _heap[0] = _heap[lastIndex];
        _heap.RemoveAt(lastIndex);

        if (_heap.Count > 0)
        {
            SiftDownUnlocked(0);
        }

        return true;
    }

    private HeapEntry CreateEntry(ApiRequest request)
    {
        return new HeapEntry(request, _nextSequence++);
    }

    /// <summary>
    /// Bottom-up heap construction. Leaves already satisfy the heap
    /// property, so only internal nodes need to sift down.
    /// </summary>
    private void HeapifyUnlocked()
    {
        for (var index = (_heap.Count / 2) - 1; index >= 0; index--)
        {
            SiftDownUnlocked(index);
        }
    }

    private void SiftUpUnlocked(int index)
    {
        while (index > 0)
        {
            var parent = (index - 1) / 2;
            if (Compare(_heap[index], _heap[parent]) >= 0)
            {
                break;
            }

            SwapUnlocked(index, parent);
            index = parent;
        }
    }

    private void SiftDownUnlocked(int index)
    {
        while (true)
        {
            var left = (index * 2) + 1;
            var right = left + 1;
            var smallest = index;

            if (left < _heap.Count && Compare(_heap[left], _heap[smallest]) < 0)
            {
                smallest = left;
            }

            if (right < _heap.Count && Compare(_heap[right], _heap[smallest]) < 0)
            {
                smallest = right;
            }

            if (smallest == index)
            {
                break;
            }

            SwapUnlocked(index, smallest);
            index = smallest;
        }
    }

    private void SwapUnlocked(int left, int right)
    {
        (_heap[left], _heap[right]) = (_heap[right], _heap[left]);
    }

    /// <summary>
    /// Orders first by priority, then by arrival sequence.
    /// The sequence tie-break makes the heap stable for equal priorities.
    /// </summary>
    private static int Compare(HeapEntry left, HeapEntry right)
    {
        var priorityCompare = left.Request.Priority.CompareTo(right.Request.Priority);
        return priorityCompare != 0
            ? priorityCompare
            : left.Sequence.CompareTo(right.Sequence);
    }

    private readonly record struct HeapEntry(ApiRequest Request, long Sequence);
}
