namespace SwiftCollab.App.Baseline;

/// <summary>
/// Educational bubble sort. Nested loops compare and swap adjacent
/// elements. The implementation does not stop early when a pass makes
/// no swaps, so already-sorted input still takes quadratic time.
/// </summary>
public static class BubbleSort
{
    public static void Sort(int[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        var length = values.Length;

        for (var pass = 0; pass < length - 1; pass++)
        {
            for (var index = 0; index < length - 1 - pass; index++)
            {
                if (values[index] > values[index + 1])
                {
                    (values[index], values[index + 1]) = (values[index + 1], values[index]);
                }
            }
        }
    }
}
