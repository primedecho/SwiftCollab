namespace SwiftCollab.App.Benchmarks;

public sealed class BenchmarkResult
{
    public required string Name { get; init; }

    public required string Dataset { get; init; }

    public required IReadOnlyList<double> RunTimesMilliseconds { get; init; }

    public double MinimumMilliseconds => RunTimesMilliseconds.Min();

    public double MaximumMilliseconds => RunTimesMilliseconds.Max();

    public double AverageMilliseconds => RunTimesMilliseconds.Average();

    public double MedianMilliseconds
    {
        get
        {
            var ordered = RunTimesMilliseconds.OrderBy(value => value).ToArray();
            var middle = ordered.Length / 2;

            return ordered.Length % 2 == 0
                ? (ordered[middle - 1] + ordered[middle]) / 2d
                : ordered[middle];
        }
    }
}
