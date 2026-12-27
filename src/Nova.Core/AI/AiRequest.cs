namespace Nova.Core.AI;

/// <summary>
/// Represents a request sent to an AI provider.
/// </summary>
public sealed record AiRequest
{
    public AiRequest(string prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            throw new ArgumentException("The prompt cannot be empty.", nameof(prompt));
        }

        Prompt = prompt;
    }

    public string Prompt { get; }
}
