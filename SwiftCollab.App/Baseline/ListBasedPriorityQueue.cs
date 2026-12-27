namespace SwiftCollab.App.Baseline;

/// <summary>
/// Educational list-based priority queue.
/// Every insertion appends the request and then sorts the entire list.
/// Dequeue always removes the first element.
/// </summary>
public sealed class ListBasedPriorityQueue
{
    private readonly List<ApiRequest> _requests = [];

    public int Count => _requests.Count;

    public bool IsEmpty => _requests.Count == 0;

    public void Enqueue(ApiRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        _requests.Add(request);
        _requests.Sort(static (left, right) => left.Priority.CompareTo(right.Priority));
    }

    public ApiRequest Dequeue()
    {
        if (_requests.Count == 0)
        {
            throw new InvalidOperationException("The priority queue is empty.");
        }

        var next = _requests[0];
        _requests.RemoveAt(0);
        return next;
    }

    public ApiRequest Peek()
    {
        if (_requests.Count == 0)
        {
            throw new InvalidOperationException("The priority queue is empty.");
        }

        return _requests[0];
    }

    public IReadOnlyList<ApiRequest> Snapshot()
    {
        return _requests.ToArray();
    }
}
