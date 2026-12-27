namespace SwiftCollab.App.Baseline;

/// <summary>
/// Baseline API request. Lower numerical <see cref="Priority"/> values
/// represent higher-priority work.
/// </summary>
public sealed class ApiRequest
{
    public ApiRequest(string endpoint, int priority)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        Endpoint = endpoint;
        Priority = priority;
    }

    public string Endpoint { get; }

    public int Priority { get; }

    public override string ToString()
    {
        return $"{Endpoint} (priority {Priority})";
    }
}
