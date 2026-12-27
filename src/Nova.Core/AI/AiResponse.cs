namespace Nova.Core.AI;

/// <summary>
/// Represents a response returned by an AI provider.
/// </summary>
public sealed record AiResponse(
    string Text,
    string ProviderId,
    string ModelId);
