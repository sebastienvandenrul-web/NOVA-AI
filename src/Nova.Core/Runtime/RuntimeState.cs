namespace Nova.Core.Runtime;

/// <summary>
/// Describes the observable lifecycle state of a local model runtime.
/// </summary>
public enum RuntimeState
{
    Unknown = 0,
    Stopped = 1,
    Starting = 2,
    Running = 3,
    Stopping = 4,
    Faulted = 5
}
