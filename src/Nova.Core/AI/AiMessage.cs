namespace Nova.Core.AI;

/// <summary>
/// A message in a chat-completion conversation.
/// </summary>
public sealed record AiMessage
{
    private static readonly HashSet<string> SupportedRoles =
        new(StringComparer.Ordinal)
        {
            "system",
            "user",
            "assistant"
        };

    public AiMessage(string role, string content)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            throw new ArgumentException("The message role cannot be empty.", nameof(role));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("The message content cannot be empty.", nameof(content));
        }

        var normalizedRole = role.Trim().ToLowerInvariant();

        if (!SupportedRoles.Contains(normalizedRole))
        {
            throw new ArgumentOutOfRangeException(
                nameof(role),
                role,
                "The role must be system, user, or assistant.");
        }

        Role = normalizedRole;
        Content = content;
    }

    public string Role { get; }

    public string Content { get; }
}
