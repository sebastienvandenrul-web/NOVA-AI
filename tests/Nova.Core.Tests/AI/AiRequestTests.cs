using Nova.Core.AI;
using Xunit;

namespace Nova.Core.Tests.AI;

public sealed class AiRequestTests
{
    [Fact]
    public void Constructor_StoresPrompt_WhenPromptIsValid()
    {
        var request = new AiRequest("Hello, NOVA.");

        Assert.Equal("Hello, NOVA.", request.Prompt);
        Assert.Single(request.Messages);
        Assert.Equal("user", request.Messages[0].Role);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Constructor_Throws_WhenPromptIsEmpty(string prompt)
    {
        Assert.Throws<ArgumentException>(() => new AiRequest(prompt));
    }

    [Fact]
    public void Constructor_CopiesConversationHistory()
    {
        var messages = new List<AiMessage>
        {
            new("system", "You are NOVA."),
            new("user", "Hello."),
            new("assistant", "Hello. How can I help?"),
            new("user", "Explain the next step.")
        };

        var request = new AiRequest(messages);
        messages.Clear();

        Assert.Equal(4, request.Messages.Count);
        Assert.Equal("Explain the next step.", request.Prompt);
        Assert.Equal("assistant", request.Messages[2].Role);
    }

    [Fact]
    public void Constructor_RejectsEmptyConversation()
    {
        Assert.Throws<ArgumentException>(() => new AiRequest([]));
    }

    [Fact]
    public void Constructor_RejectsConversationWithoutUserMessage()
    {
        var messages = new[]
        {
            new AiMessage("system", "You are NOVA.")
        };

        Assert.Throws<ArgumentException>(() => new AiRequest(messages));
    }

    [Fact]
    public void Constructor_RejectsConversationEndingWithAssistantMessage()
    {
        var messages = new[]
        {
            new AiMessage("user", "Hello."),
            new AiMessage("assistant", "Hi.")
        };

        Assert.Throws<ArgumentException>(() => new AiRequest(messages));
    }

    [Theory]
    [InlineData("")]
    [InlineData("developer")]
    [InlineData("tool")]
    public void AiMessage_RejectsUnsupportedRoles(string role)
    {
        Assert.ThrowsAny<ArgumentException>(() => new AiMessage(role, "Content"));
    }

    [Fact]
    public void AiMessage_NormalizesRole()
    {
        var message = new AiMessage(" USER ", "Hello.");

        Assert.Equal("user", message.Role);
    }
}
