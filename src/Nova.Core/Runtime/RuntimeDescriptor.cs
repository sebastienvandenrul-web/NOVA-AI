namespace Nova.Core.Runtime;

/// <summary>
/// Describes a runtime installation without exposing secrets or machine-specific paths.
/// </summary>
public sealed record RuntimeDescriptor(
    string Id,
    string DisplayName,
    string Version,
    bool IsManagedByNova);
