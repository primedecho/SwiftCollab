namespace SwiftCollab.App.Optimization;

/// <summary>
/// Executes one validated task name. Tests inject a scripted runner so
/// permanent, transient and unexpected failures can be reproduced
/// without depending on timing or external systems.
/// </summary>
public interface ITaskRunner
{
    void Execute(string taskName, int attempt);
}
