# SwiftCollab

## Project overview

SwiftCollab is a .NET 10 console project for data structures and algorithms. Later stages will implement:

- Binary trees
- Priority queues
- Sorting algorithms
- Resilient task execution

This initial stage establishes the solution, test project, documentation folders, and public repository. Algorithm implementations are intentionally deferred.

Public repository: [https://github.com/primedecho/SwiftCollab](https://github.com/primedecho/SwiftCollab)

## Application architecture

```text
SwiftCollab/
├── SwiftCollab.sln
├── SwiftCollab.App/                 C# console application
├── SwiftCollab.Tests/               NUnit test project
├── docs/                            Design notes and analysis
├── benchmarks/                      Measured performance results
├── submission/                      Submission artifacts
├── baseline/                        Baseline implementations and measurements
├── global.json
├── .gitignore
└── README.md
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

The repository pins SDK `10.0.405` in `global.json`.

## Build

```powershell
dotnet restore SwiftCollab.sln
dotnet build SwiftCollab.sln
```

## Run the application

```powershell
dotnet run --project SwiftCollab.App
```

## Run tests

```powershell
dotnet test SwiftCollab.sln
```
