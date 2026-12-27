using System.Net;
using System.Text;
using System.Text.Json;
using Nova.Core.AI;
using Xunit;

namespace Nova.Core.Tests.AI;

public sealed class OpenAiCompatibleProviderTests
{
    [Fact]
    public async Task GenerateAsync_SendsChatCompletionRequest_AndReturnsAssistantText()
    {
        var handler = new StubHttpMessageHandler(async (request, _) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal(
                "http://127.0.0.1:11434/v1/chat/completions",
                request.RequestUri?.ToString());
            Assert.Equal("Bearer local-test-key", request.Headers.Authorization?.ToString());

            var body = await request.Content!.ReadAsStringAsync();
            using var json = JsonDocument.Parse(body);

            Assert.Equal("test-model", json.RootElement.GetProperty("model").GetString());
            Assert.False(json.RootElement.GetProperty("stream").GetBoolean());

            var messages = json.RootElement.GetProperty("messages");
            Assert.Equal("user", messages[0].GetProperty("role").GetString());
            Assert.Equal("Hello, NOVA.", messages[0].GetProperty("content").GetString());

            return JsonResponse(
                """{"choices":[{"message":{"role":"assistant","content":"Hello from the test provider."}}]}""");
        });

        using var httpClient = new HttpClient(handler);
        var provider = new OpenAiCompatibleProvider(
            httpClient,
            new Uri("http://127.0.0.1:11434/v1/chat/completions"),
            "test-model",
            apiKey: "local-test-key");

        var response = await provider.GenerateAsync(new AiRequest("Hello, NOVA."));

        Assert.Equal("Hello from the test provider.", response.Text);
        Assert.Equal("openai-compatible", response.ProviderId);
        Assert.Equal("test-model", response.ModelId);
        Assert.True(provider.Descriptor.IsLocal);
        Assert.False(provider.Descriptor.SupportsStreaming);
    }

    [Fact]
    public void Constructor_RejectsRemotePlainHttpEndpoint()
    {
        using var httpClient = new HttpClient();

        var exception = Assert.Throws<ArgumentException>(() =>
            new OpenAiCompatibleProvider(
                httpClient,
                new Uri("http://api.example.com/v1/chat/completions"),
                "test-model"));

        Assert.Contains("HTTPS", exception.Message);
    }

    [Fact]
    public async Task GenerateAsync_ThrowsHttpRequestException_WhenEndpointReturnsError()
    {
        var handler = new StubHttpMessageHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));

        using var httpClient = new HttpClient(handler);
        var provider = new OpenAiCompatibleProvider(
            httpClient,
            new Uri("https://api.example.com/v1/chat/completions"),
            "test-model",
            apiKey: "test-key");

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            provider.GenerateAsync(new AiRequest("Hello")));
    }

    [Fact]
    public async Task GenerateAsync_ThrowsInvalidDataException_WhenResponseHasNoAssistantText()
    {
        var handler = new StubHttpMessageHandler((_, _) =>
            Task.FromResult(JsonResponse("""{"choices":[{"message":{"role":"assistant"}}]}""")));

        using var httpClient = new HttpClient(handler);
        var provider = new OpenAiCompatibleProvider(
            httpClient,
            new Uri("https://api.example.com/v1/chat/completions"),
            "test-model");

        await Assert.ThrowsAsync<InvalidDataException>(() =>
            provider.GenerateAsync(new AiRequest("Hello")));
    }

    private static HttpResponseMessage JsonResponse(string json) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsync)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            sendAsync(request, cancellationToken);
    }
}
