using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;

var measureBaseline = args.Contains("--measure-baseline", StringComparer.OrdinalIgnoreCase);
var demo = args.Length == 0 || args.Contains("--demo", StringComparer.OrdinalIgnoreCase);

if (demo)
{
    BaselineDemo.Run(Console.Out);
}

if (measureBaseline)
{
    var options = new BenchmarkOptions();
    var results = BaselineBenchmarkRunner.Run(options);
    BaselineBenchmarkRunner.WriteReport(Console.Out, results, options);
}

if (!demo && !measureBaseline)
{
    Console.WriteLine("SwiftCollab");
    Console.WriteLine("Use --demo to run the baseline demonstrations.");
    Console.WriteLine("Use --measure-baseline to run the reproducible Stopwatch benchmarks.");
}
