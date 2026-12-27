using SwiftCollab.App.Baseline;

namespace SwiftCollab.App.Benchmarks;

/// <summary>
/// Deterministic dataset factory. The same seed and size always produce
/// the same values, so baseline measurements can be repeated.
/// </summary>
public static class DeterministicDatasets
{
    public const int DefaultSeed = 20261227;

    public static int[] CreateSortedIntegers(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var values = new int[count];
        for (var index = 0; index < count; index++)
        {
            values[index] = index + 1;
        }

        return values;
    }

    public static int[] CreateReverseSortedIntegers(int count)
    {
        var values = CreateSortedIntegers(count);
        Array.Reverse(values);
        return values;
    }

    public static int[] CreateIntegersWithDuplicatesAndNegatives(int count, int seed = DefaultSeed)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var random = new Random(seed);
        var values = new int[count];

        for (var index = 0; index < count; index++)
        {
            values[index] = random.Next(-count, count + 1);
        }

        return values;
    }

    public static int[] CreateShuffledIntegers(int count, int seed = DefaultSeed)
    {
        var values = CreateSortedIntegers(count);
        var random = new Random(seed);

        for (var index = values.Length - 1; index > 0; index--)
        {
            var swapIndex = random.Next(index + 1);
            (values[index], values[swapIndex]) = (values[swapIndex], values[index]);
        }

        return values;
    }

    public static ApiRequest[] CreateApiRequests(int count, int seed = DefaultSeed)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var random = new Random(seed);
        var requests = new ApiRequest[count];

        for (var index = 0; index < count; index++)
        {
            var priority = random.Next(1, 11);
            requests[index] = new ApiRequest($"/api/resource/{index + 1}", priority);
        }

        return requests;
    }

    public static string?[] CreateSuccessfulTasks(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var tasks = new string?[count];
        for (var index = 0; index < count; index++)
        {
            tasks[index] = $"Process-{index + 1:D5}";
        }

        return tasks;
    }

    public static string?[] CreateTasksWithFailures(int count)
    {
        var tasks = CreateSuccessfulTasks(count);
        if (count >= 3)
        {
            tasks[count / 2] = "Fail-checkpoint";
        }

        if (count >= 5)
        {
            tasks[count - 1] = null;
        }

        return tasks;
    }
}
