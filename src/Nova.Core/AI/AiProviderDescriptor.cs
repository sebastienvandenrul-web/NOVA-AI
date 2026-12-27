namespace Nova.Core.AI;

/// <summary>
/// Describes an AI provider without exposing provider credentials.
/// </summary>
public sealed record AiProviderDescriptor(
    string Id,
    string DisplayName,
    bool SupportsStreaming,
    bool IsLocal);
