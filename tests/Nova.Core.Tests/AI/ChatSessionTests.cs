using Nova.Core.AI;
using Xunit;

namespace Nova.Core.Tests.AI;

public sealed class ChatSessionTests
{
    [Fact]
    public async Task SendAsync_PreservesConversationHistoryAcrossTurns()
    {
        var provider = new StubAiProvider((request, _) =>
        {
            var responseText = request.Messages.Count switch
            {
                2 => "Hello. How can I help?",
                4 => "A conversation keeps the earlier messages as context.",
                _ => throw new InvalidOperationException("Unexpected conversation length.")
            };

            return Task.FromResult(new AiResponse(
                responseText,
                "test-provider",
                "test-model"));
        });

        var session = new ChatSession(provider, "You are NOVA.");

        var firstResponse = await session.SendAsync("Hello.");
        var secondResponse = await session.SendAsync("What is a conversation?");

        Assert.Equal("Hello. How can I help?", firstResponse.Text);
        Assert.Equal(
            "A conversation keeps the earlier messages as context.",
            secondResponse.Text);

        Assert.Equal(2, provider.Requests.Count);
        Assert.Collection(
            provider.Requests[0].Messages,
            message => Assert.Equal(("system", "You are NOVA."), (message.Role, message.Content)),
            message => Assert.Equal(("user", "Hello."), (message.Role, message.Content)));

        Assert.Collection(
            provider.Requests[1].Messages,
            message => Assert.Equal(("system", "You are NOVA."), (message.Role, message.Content)),
            message => Assert.Equal(("user", "Hello."), (message.Role, message.Content)),
            message => Assert.Equal(("assistant", "Hello. How can I help?"), (message.Role, message.Content)),
            message => Assert.Equal(("user", "What is a conversation?"), (message.Role, message.Content)));

        Assert.Equal(5, session.Messages.Count);
        Assert.Equal("assistant", session.Messages[^1].Role);
    }

    [Fact]
    public async Task SendAsync_RollsBackUserMessageWhenProviderFails()
    {
        var provider = new StubAiProvider((_, _) =>
            throw new InvalidOperationException("Provider unavailable."));

        var session = new ChatSession(provider, "You are NOVA.");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            session.SendAsync("This request will fail."));

        Assert.Single(session.Messages);
        Assert.Equal("system", session.Messages[0].Role);
    }

    [Fact]
    public async Task SendAsync_RejectsEmptyPromptWithoutCallingProvider()
    {
        var provider = new StubAiProvider((_, _) =>
            throw new InvalidOperationException("The provider should not be called."));

        var session = new ChatSession(provider);

        await Assert.ThrowsAsync<ArgumentException>(() => session.SendAsync(" "));

        Assert.Empty(session.Messages);
        Assert.Empty(provider.Requests);
    }

    [Fact]
    public async Task SendAsync_CancellationBeforeSendDoesNotChangeHistory()
    {
        var provider = new StubAiProvider((_, _) =>
            Task.FromResult(new AiResponse("Not expected.", "test-provider", "test-model")));

        var session = new ChatSession(provider);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            session.SendAsync("Cancelled.", cancellation.Token));

        Assert.Empty(session.Messages);
        Assert.Empty(provider.Requests);
    }

    private sealed class StubAiProvider(
        Func<AiRequest, CancellationToken, Task<AiResponse>> generateAsync)
        : IAiProvider
    {
        public AiProviderDescriptor Descriptor { get; } =
            new("test-provider", "Test Provider", SupportsStreaming: false, IsLocal: true);

        public List<AiRequest> Requests { get; } = [];

        public Task<AiResponse> GenerateAsync(
            AiRequest request,
            CancellationToken cancellationToken = default)
        {
            Requests.Add(request);
            return generateAsync(request, cancellationToken);
        }
    }
}
