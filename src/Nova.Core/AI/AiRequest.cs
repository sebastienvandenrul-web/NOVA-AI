namespace Nova.Core.AI;

/// <summary>
/// Represents a chat-completion request with its conversation context.
/// </summary>
public sealed record AiRequest
{
    /// <summary>
    /// Creates a single-turn request containing one user message.
    /// </summary>
    public AiRequest(string prompt)
        : this([new AiMessage("user", prompt)])
    {
    }

    /// <summary>
    /// Creates a request from an ordered conversation history.
    /// The final message must be from the user because the provider is expected
    /// to generate the next assistant response.
    /// </summary>
    public AiRequest(IEnumerable<AiMessage> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);

        var snapshot = messages.ToArray();

        if (snapshot.Length == 0)
        {
            throw new ArgumentException("The conversation cannot be empty.", nameof(messages));
        }

        if (snapshot.Any(message => message is null))
        {
            throw new ArgumentException(
                "The conversation cannot contain null messages.",
                nameof(messages));
        }

        if (!snapshot.Any(message => message.Role == "user"))
        {
            throw new ArgumentException(
                "The conversation must contain at least one user message.",
                nameof(messages));
        }

        if (snapshot[^1].Role != "user")
        {
            throw new ArgumentException(
                "The final conversation message must be from the user.",
                nameof(messages));
        }

        Messages = Array.AsReadOnly(snapshot);
    }

    /// <summary>
    /// Gets the ordered messages sent to the provider.
    /// </summary>
    public IReadOnlyList<AiMessage> Messages { get; }

    /// <summary>
    /// Gets the final user prompt for callers that only need the latest message.
    /// </summary>
    public string Prompt => Messages[^1].Content;
}
