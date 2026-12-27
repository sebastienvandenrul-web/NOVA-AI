namespace Nova.Core.Runtime;

/// <summary>
/// Defines lifecycle operations for a local model runtime.
/// Implementations must provide process ownership, cancellation, and failure handling.
/// </summary>
public interface IModelRuntime
{
    RuntimeDescriptor Descriptor { get; }

    RuntimeState State { get; }

    Task StartAsync(CancellationToken cancellationToken = default);

    Task StopAsync(CancellationToken cancellationToken = default);
}
