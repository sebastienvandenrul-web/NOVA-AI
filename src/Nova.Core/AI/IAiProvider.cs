namespace Nova.Core.AI;

/// <summary>
/// Defines the provider-neutral interface used by NOVA orchestration.
/// Provider-specific options belong in provider implementations, not this contract.
/// </summary>
public interface IAiProvider
{
    AiProviderDescriptor Descriptor { get; }

    Task<AiResponse> GenerateAsync(
        AiRequest request,
        CancellationToken cancellationToken = default);
}
