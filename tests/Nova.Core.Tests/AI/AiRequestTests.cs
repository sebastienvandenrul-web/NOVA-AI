using Xunit;
using Nova.Core.AI;

namespace Nova.Core.Tests.AI;

public sealed class AiRequestTests
{
    [Fact]
    public void Constructor_StoresPrompt_WhenPromptIsValid()
    {
        var request = new AiRequest("Hello, NOVA.");

        Assert.Equal("Hello, NOVA.", request.Prompt);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Constructor_Throws_WhenPromptIsEmpty(string prompt)
    {
        Assert.Throws<ArgumentException>(() => new AiRequest(prompt));
    }
}
