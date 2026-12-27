namespace Nova.Core.AI;

/// <summary>
/// Maintains the in-memory message history for one chat session.
/// Conversation history is not persisted by this class.
/// </summary>
public sealed class ChatSession
{
    private readonly IAiProvider _provider;
    private readonly List<AiMessage> _messages = [];
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly object _messagesLock = new();

    public ChatSession(IAiProvider provider, string? systemPrompt = null)
    {
        ArgumentNullException.ThrowIfNull(provider);
        _provider = provider;

        if (!string.IsNullOrWhiteSpace(systemPrompt))
        {
            _messages.Add(new AiMessage("system", systemPrompt));
        }
    }

    /// <summary>
    /// Returns a read-only snapshot of the current in-memory conversation.
    /// </summary>
    public IReadOnlyList<AiMessage> Messages
    {
        get
        {
            lock (_messagesLock)
            {
                return Array.AsReadOnly(_messages.ToArray());
            }
        }
    }

    /// <summary>
    /// Adds a user message, requests the next assistant response, and stores it.
    /// Failed or cancelled requests roll back the pending user message.
    /// Concurrent sends are serialized to preserve conversation ordering.
    /// </summary>
    public async Task<AiResponse> SendAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            throw new ArgumentException("The prompt cannot be empty.", nameof(prompt));
        }

        await _sendLock.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var userMessage = new AiMessage("user", prompt);
            AiMessage[] conversationSnapshot;

            lock (_messagesLock)
            {
                _messages.Add(userMessage);
                conversationSnapshot = _messages.ToArray();
            }

            try
            {
                var response = await _provider.GenerateAsync(
                    new AiRequest(conversationSnapshot),
                    cancellationToken).ConfigureAwait(false);

                if (response is null || string.IsNullOrWhiteSpace(response.Text))
                {
                    throw new InvalidDataException(
                        "The AI provider returned an empty assistant response.");
                }

                lock (_messagesLock)
                {
                    _messages.Add(new AiMessage("assistant", response.Text));
                }

                return response;
            }
            catch
            {
                lock (_messagesLock)
                {
                    if (_messages.Count > 0
                        && ReferenceEquals(_messages[^1], userMessage))
                    {
                        _messages.RemoveAt(_messages.Count - 1);
                    }
                }

                throw;
            }
        }
        finally
        {
            _sendLock.Release();
        }
    }
}
