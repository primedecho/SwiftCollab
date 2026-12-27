namespace SwiftCollab.App.Optimization;

/// <summary>
/// Controls when parallel merge sort creates tasks and how many cores
/// those tasks may use.
/// </summary>
public sealed class ParallelMergeSortOptions
{
    /// <summary>
    /// Subarrays shorter than this length are sorted sequentially.
    /// A low threshold creates many tiny tasks whose scheduling cost
    /// can exceed the sorting work.
    /// </summary>
    public int ParallelThreshold { get; init; } = 2_048;

    /// <summary>
    /// Upper bound on concurrent sort tasks. The default uses the
    /// machine processor count and prevents unbounded task creation.
    /// </summary>
    public int MaxDegreeOfParallelism { get; init; } = Environment.ProcessorCount;
}
