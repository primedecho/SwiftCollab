# Optimizing API request scheduling

Activity 2 replaces the original list-based priority queue with an explicit binary min-heap. The original implementation remains in [`SwiftCollab.App/Baseline/ListBasedPriorityQueue.cs`](../SwiftCollab.App/Baseline/ListBasedPriorityQueue.cs). The optimized queue is [`SwiftCollab.App/Optimization/HeapPriorityQueue.cs`](../SwiftCollab.App/Optimization/HeapPriorityQueue.cs).

Measured enqueue, dequeue, and total processing times are in [`benchmarks/02-Priority-Queue.md`](../benchmarks/02-Priority-Queue.md).

## Original limitation

`ListBasedPriorityQueue` appends each `ApiRequest` and then sorts the entire list. That makes every enqueue O(n log n). Dequeue removes the first list element and shifts the remaining items, which is O(n). Equal priorities are not stable because `List.Sort` is not a stable sort. The baseline queue is also unsynchronized, so concurrent producers or consumers can corrupt the list.

The request model is unchanged:

- `Endpoint`
- `Priority`

Lower numerical priority values still represent higher processing priority. Priority `1` is processed before priority `5`.

## Heap design

`HeapPriorityQueue` stores requests in a binary min-heap implemented with a `List<HeapEntry>`. The heap is written directly. It does not wrap `PriorityQueue<TElement, TPriority>` or another library collection.

Each internal entry stores:

- the `ApiRequest`
- a monotonically increasing sequence number assigned at insertion

The heap is ordered first by priority, then by sequence number. Equal priorities therefore leave the queue in arrival order.

Array indexes follow the usual binary-heap layout:

- parent of `i` is `(i - 1) / 2`
- left child of `i` is `2i + 1`
- right child of `i` is `2i + 2`

The minimum request is always at index 0.

### Enqueue

Single-item `Enqueue` appends the new entry and sifts it up while it is smaller than its parent. The sift path is the height of the heap, so the worst-case heap work is O(log n).

### Batch enqueue

`EnqueueRange` appends every request in the supplied order, assigning sequence numbers in that same order, then rebuilds the heap from the bottom up.

Floyd heap construction starts at the last parent and sifts each internal node down. Leaves already satisfy the heap property. The construction cost is O(n), which is cheaper than inserting the same batch one item at a time when the batch is large.

If the queue already contains requests, the existing entries keep their earlier sequence numbers. A later batch therefore cannot overtake an earlier request that has the same priority.

### Dequeue

`Dequeue` returns the root, moves the last leaf into index 0, removes the leftover last slot, and sifts the moved entry down. The sift path is again O(log n).

### Peek and Count

`Peek` returns the root without changing the heap, so it is O(1). `Count` reads the list length.

### Empty queue handling

| Method | Empty behavior |
| --- | --- |
| `Dequeue` | Throws `InvalidOperationException` |
| `Peek` | Throws `InvalidOperationException` |
| `TryDequeue` | Returns `false` and a null request |
| `TryPeek` | Returns `false` and a null request |
| `Count` | Returns 0 |

Concurrent consumers use `TryDequeue` so an empty queue is a normal result rather than a race between `Count` and `Dequeue`.

## Synchronization

Every public operation takes the same private lock. The lock covers sequence assignment, list mutation, and the following sift or heapify. Two threads therefore cannot enqueue or dequeue against a half-updated heap.

`Count`, `Peek`, and the try-methods also take the lock so a reader cannot observe a torn state.

The sequence counter is updated only while the lock is held. Concurrent producers still receive unique, increasing sequence numbers, and equal-priority requests keep the order in which their enqueue calls acquired the lock.

The lock makes the heap safe for multiple producers and multiple consumers. It also adds a constant synchronization cost to every operation. That cost is visible on small dequeue-only measurements, where the unsynchronized baseline can still finish a short drain quickly.

## Theoretical complexity

| Operation | Original `List.Sort` queue | Binary min-heap |
| --- | --- | --- |
| Enqueue one request | O(n log n) | O(log n) worst-case heap work |
| Dequeue | O(n) | O(log n) worst-case heap work |
| Peek | O(1) | O(1) |
| Count | O(1) | O(1) |
| Batch enqueue of k requests into a queue of size n | O(k · (n+k) log(n+k)) if inserted one by one | O(n + k) heap construction |
| Enqueue n requests, then dequeue all | About O(n² log n) | O(n log n) |

List growth can occasionally copy the backing array. That copy is outside the heap sift itself. The documented O(log n) bounds refer to the heap operations after the new entry has a slot.

## Development decisions

- The original list queue was kept unchanged so the comparison still uses repeated full-list sorting.
- `ApiRequest` stayed a simple endpoint/priority model. Sequence numbers live in the heap entry, not on the public request.
- The heap was implemented explicitly with sift-up, sift-down, and bottom-up heapify.
- Equal priorities use a sequence number so scheduling is stable.
- Batch enqueue heapifies once instead of sifting after every appended item.
- A single lock serializes heap mutations. `TryDequeue` and `TryPeek` give concurrent callers a safe empty-queue path.
- The comparison runner uses the same deterministic API request datasets for both queues and times enqueue, dequeue, and total processing separately. Dequeue timings exclude the untimed setup that fills the queue.

## Verification

```powershell
dotnet build SwiftCollab.sln
dotnet test SwiftCollab.sln
dotnet run --project SwiftCollab.App -c Release -- --compare-priority-queue
```

The NUnit suite covers priority ordering, equal-priority ordering, empty-queue handling, batch enqueue, concurrent producers, concurrent consumers, mixed producers and consumers, and a 5,000-request workload.
