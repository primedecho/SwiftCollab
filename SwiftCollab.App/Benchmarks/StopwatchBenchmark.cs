using System.Diagnostics;

namespace SwiftCollab.App.Benchmarks;

/// <summary>
/// Reproducible wall-clock measurement helper. Warm-up runs are discarded.
/// Each measured run receives a fresh action so callers can rebuild datasets.
/// </summary>
public static class StopwatchBenchmark
{
    public static BenchmarkResult Measure(
        string name,
        string dataset,
        Action action,
        BenchmarkOptions options)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(options);

        for (var warmup = 0; warmup < options.WarmupRuns; warmup++)
        {
            action();
        }

        var times = new double[options.MeasuredRuns];

        for (var run = 0; run < options.MeasuredRuns; run++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var stopwatch = Stopwatch.StartNew();
            action();
            stopwatch.Stop();
            times[run] = stopwatch.Elapsed.TotalMilliseconds;
        }

        return new BenchmarkResult
        {
            Name = name,
            Dataset = dataset,
            RunTimesMilliseconds = times
        };
    }
}
