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

    /// <summary>
    /// Times <paramref name="action"/> after an untimed <paramref name="setup"/>.
    /// Use this when a measurement should exclude dataset construction,
    /// such as dequeue-only timings.
    /// </summary>
    public static BenchmarkResult Measure<T>(
        string name,
        string dataset,
        Func<T> setup,
        Action<T> action,
        BenchmarkOptions options)
    {
        ArgumentNullException.ThrowIfNull(setup);
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(options);

        for (var warmup = 0; warmup < options.WarmupRuns; warmup++)
        {
            action(setup());
        }

        var times = new double[options.MeasuredRuns];

        for (var run = 0; run < options.MeasuredRuns; run++)
        {
            var state = setup();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var stopwatch = Stopwatch.StartNew();
            action(state);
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
