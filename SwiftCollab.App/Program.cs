using SwiftCollab.App;
using SwiftCollab.App.Baseline;
using SwiftCollab.App.Benchmarks;

var measureBaseline = args.Contains("--measure-baseline", StringComparer.OrdinalIgnoreCase);
var compareBinaryTree = args.Contains("--compare-binary-tree", StringComparer.OrdinalIgnoreCase);
var comparePriorityQueue = args.Contains("--compare-priority-queue", StringComparer.OrdinalIgnoreCase);
var compareSorting = args.Contains("--compare-sorting", StringComparer.OrdinalIgnoreCase);
var compareTaskExecution = args.Contains("--compare-task-execution", StringComparer.OrdinalIgnoreCase);
var demo = args.Contains("--demo", StringComparer.OrdinalIgnoreCase);
var menu = args.Length == 0 || args.Contains("--menu", StringComparer.OrdinalIgnoreCase);

if (menu && !measureBaseline && !compareBinaryTree && !comparePriorityQueue && !compareSorting && !compareTaskExecution && !demo)
{
    new ConsoleMenu(Console.In, Console.Out).Run();
    return;
}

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

if (compareBinaryTree)
{
    var options = new BenchmarkOptions
    {
        WarmupRuns = 20
    };
    var results = BinaryTreeComparisonRunner.Run(options);
    BinaryTreeComparisonRunner.WriteReport(Console.Out, results, options);
}

if (comparePriorityQueue)
{
    var options = new BenchmarkOptions
    {
        WarmupRuns = 20
    };
    var results = PriorityQueueComparisonRunner.Run(options);
    PriorityQueueComparisonRunner.WriteReport(Console.Out, results, options);
}

if (compareSorting)
{
    var options = new BenchmarkOptions
    {
        WarmupRuns = 8
    };
    var results = SortingComparisonRunner.Run(options);
    SortingComparisonRunner.WriteReport(Console.Out, results, options);
}

if (compareTaskExecution)
{
    var options = new BenchmarkOptions
    {
        WarmupRuns = 8
    };
    var results = TaskExecutionComparisonRunner.Run(options);
    TaskExecutionComparisonRunner.WriteReport(Console.Out, results, options);
}

if (!menu && !demo && !measureBaseline && !compareBinaryTree && !comparePriorityQueue && !compareSorting && !compareTaskExecution)
{
    Console.WriteLine("SwiftCollab");
    Console.WriteLine("Run the application with no arguments to open the interactive menu.");
    Console.WriteLine("Use --demo to run the baseline demonstrations.");
    Console.WriteLine("Use --measure-baseline to run the reproducible Stopwatch benchmarks.");
    Console.WriteLine("Use --compare-binary-tree to compare the original BST with the AVL tree.");
    Console.WriteLine("Use --compare-priority-queue to compare the original list queue with the binary min-heap.");
    Console.WriteLine("Use --compare-sorting to compare bubble sort with sequential and parallel merge sort.");
    Console.WriteLine("Use --compare-task-execution to compare the original and resilient task executors.");
}
