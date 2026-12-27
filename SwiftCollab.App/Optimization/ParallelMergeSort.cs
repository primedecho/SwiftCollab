namespace SwiftCollab.App.Optimization;

/// <summary>
/// Parallel merge sort. Independent halves are sorted concurrently
/// while each half is large enough and unused parallel capacity remains.
/// Left and right recursive calls write only to their own array and
/// buffer slices, so they never overlap. The merge step stays sequential
/// and runs only after both halves have finished.
/// Parallel sorting can be slower than sequential sorting when the
/// dataset is small, the threshold is too low, or task scheduling and
/// memory traffic cost more than the saved comparison work.
/// </summary>
public sealed class ParallelMergeSort
{
    private readonly ParallelMergeSortOptions _options;
    private int[] _buffer = [];

    public ParallelMergeSort(ParallelMergeSortOptions? options = null)
    {
        _options = options ?? new ParallelMergeSortOptions();

        if (_options.ParallelThreshold < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "Parallel threshold must be at least 2.");
        }

        if (_options.MaxDegreeOfParallelism < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "Max degree of parallelism must be at least 1.");
        }
    }

    public void Sort(int[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length < 2)
        {
            return;
        }

        EnsureBuffer(values.Length);

        // Depth is bounded by log2(max degree). That creates about
        // MaxDegreeOfParallelism leaf tasks instead of a task per merge.
        var maxParallelDepth = _options.MaxDegreeOfParallelism <= 1
            ? 0
            : (int)Math.Floor(Math.Log2(_options.MaxDegreeOfParallelism));

        SortRange(values, _buffer, 0, values.Length - 1, depth: 0, maxParallelDepth);
    }

    private void SortRange(int[] values, int[] buffer, int left, int right, int depth, int maxParallelDepth)
    {
        if (left >= right)
        {
            return;
        }

        var length = right - left + 1;
        var middle = left + ((right - left) / 2);
        var canParallelize = length >= _options.ParallelThreshold && depth < maxParallelDepth;

        if (canParallelize)
        {
            // The left call owns [left, middle] and the right call owns
            // [middle + 1, right]. Those ranges, and the matching buffer
            // slices, do not overlap.
            Parallel.Invoke(
                new ParallelOptions { MaxDegreeOfParallelism = _options.MaxDegreeOfParallelism },
                () => SortRange(values, buffer, left, middle, depth + 1, maxParallelDepth),
                () => SortRange(values, buffer, middle + 1, right, depth + 1, maxParallelDepth));
        }
        else
        {
            MergeSort.SortRange(values, buffer, left, middle);
            MergeSort.SortRange(values, buffer, middle + 1, right);
        }

        MergeSort.Merge(values, buffer, left, middle, right);
    }

    private void EnsureBuffer(int length)
    {
        if (_buffer.Length < length)
        {
            _buffer = new int[length];
        }
    }
}
