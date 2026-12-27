using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Nova.Core.AI;

/// <summary>
/// Sends chat-completion requests to an OpenAI-compatible Chat Completions endpoint.
/// This supports compatible local runtimes as well as HTTPS-hosted providers.
/// </summary>
public sealed class OpenAiCompatibleProvider : IAiProvider
{
    private readonly HttpClient _httpClient;
    private readonly Uri _endpoint;
    private readonly string _modelId;
    private readonly string? _apiKey;

    public OpenAiCompatibleProvider(
        HttpClient httpClient,
        Uri endpoint,
        string modelId,
        string? apiKey = null,
        string id = "openai-compatible",
        string displayName = "OpenAI-compatible")
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(endpoint);

        if (!endpoint.IsAbsoluteUri)
        {
            throw new ArgumentException("The endpoint must be an absolute URI.", nameof(endpoint));
        }

        if (endpoint.Scheme != Uri.UriSchemeHttps
            && !(endpoint.Scheme == Uri.UriSchemeHttp && endpoint.IsLoopback))
        {
            throw new ArgumentException(
                "Use HTTPS for remote endpoints. Plain HTTP is permitted only for loopback endpoints.",
                nameof(endpoint));
        }

        if (!string.IsNullOrEmpty(endpoint.UserInfo))
        {
            throw new ArgumentException(
                "Credentials must not be embedded in the endpoint URI.",
                nameof(endpoint));
        }

        if (string.IsNullOrWhiteSpace(modelId))
        {
            throw new ArgumentException("The model ID cannot be empty.", nameof(modelId));
        }

        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("The provider ID cannot be empty.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("The display name cannot be empty.", nameof(displayName));
        }

        _httpClient = httpClient;
        _endpoint = endpoint;
        _modelId = modelId.Trim();
        _apiKey = string.IsNullOrWhiteSpace(apiKey) ? null : apiKey.Trim();

        Descriptor = new AiProviderDescriptor(
            id.Trim(),
            displayName.Trim(),
            SupportsStreaming: false,
            IsLocal: endpoint.IsLoopback);
    }

    public AiProviderDescriptor Descriptor { get; }

    public async Task<AiResponse> GenerateAsync(
        AiRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var messages = request.Messages
            .Select(message => new ChatMessage(message.Role, message.Content))
            .ToArray();

        using var message = new HttpRequestMessage(HttpMethod.Post, _endpoint)
        {
            Content = JsonContent.Create(new ChatCompletionRequest(
                _modelId,
                messages,
                Stream: false))
        };

        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (_apiKey is not null)
        {
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        using var response = await _httpClient.SendAsync(
            message,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);

        response.EnsureSuccessStatusCode();

        var payload = await response.Content
            .ReadFromJsonAsync<ChatCompletionResponse>(cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        var text = payload?.Choices?.FirstOrDefault()?.Message?.Content;

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidDataException(
                "The provider response did not contain text in choices[0].message.content.");
        }

        return new AiResponse(text, Descriptor.Id, _modelId);
    }

    private sealed record ChatCompletionRequest(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("messages")] IReadOnlyList<ChatMessage> Messages,
        [property: JsonPropertyName("stream")] bool Stream);

    private sealed record ChatMessage(
        [property: JsonPropertyName("role")] string Role,
        [property: JsonPropertyName("content")] string Content);

    private sealed record ChatCompletionResponse(
        [property: JsonPropertyName("choices")] IReadOnlyList<ChatChoice>? Choices);

    private sealed record ChatChoice(
        [property: JsonPropertyName("message")] ChatMessageResponse? Message);

    private sealed record ChatMessageResponse(
        [property: JsonPropertyName("content")] string? Content);
}
