namespace SwiftCollab.App.Optimization;

/// <summary>
/// Sequential merge sort. The algorithm divides the array, sorts each
/// half, and merges the halves in linear time. Worst-case time is
/// O(n log n) because the recursion depth is log n and each level
/// merges n elements.
/// One temporary buffer is allocated for the whole sort and reused by
/// every merge, so the implementation does not allocate a new array
/// at each recursive call.
/// </summary>
public sealed class MergeSort
{
    private int[] _buffer = [];

    public void Sort(int[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length < 2)
        {
            return;
        }

        EnsureBuffer(values.Length);
        SortRange(values, _buffer, 0, values.Length - 1);
    }

    internal static void SortRange(int[] values, int[] buffer, int left, int right)
    {
        if (left >= right)
        {
            return;
        }

        var middle = left + ((right - left) / 2);
        SortRange(values, buffer, left, middle);
        SortRange(values, buffer, middle + 1, right);
        Merge(values, buffer, left, middle, right);
    }

    /// <summary>
    /// Merges two already sorted neighbor ranges. The source values are
    /// copied into the matching buffer slice first, then written back in
    /// ascending order. Using '&lt;=' when taking from the left half keeps
    /// the sort stable for duplicate values.
    /// </summary>
    internal static void Merge(int[] values, int[] buffer, int left, int middle, int right)
    {
        var length = right - left + 1;
        Array.Copy(values, left, buffer, left, length);

        var leftIndex = left;
        var rightIndex = middle + 1;
        var writeIndex = left;

        while (leftIndex <= middle && rightIndex <= right)
        {
            if (buffer[leftIndex] <= buffer[rightIndex])
            {
                values[writeIndex++] = buffer[leftIndex++];
            }
            else
            {
                values[writeIndex++] = buffer[rightIndex++];
            }
        }

        while (leftIndex <= middle)
        {
            values[writeIndex++] = buffer[leftIndex++];
        }

        while (rightIndex <= right)
        {
            values[writeIndex++] = buffer[rightIndex++];
        }
    }

    private void EnsureBuffer(int length)
    {
        if (_buffer.Length < length)
        {
            _buffer = new int[length];
        }
    }
}
