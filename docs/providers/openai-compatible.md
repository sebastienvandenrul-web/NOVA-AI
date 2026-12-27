# OpenAI-Compatible Chat Completions Provider

> **Status:** Initial implementation. Non-streaming chat with caller-supplied conversation history.

NOVA includes a provider for services that expose an OpenAI-compatible Chat Completions endpoint. It uses the provider-neutral `IAiProvider` contract and does not require a provider-specific SDK.

## Supported behaviour

- Sends ordered system, user, and assistant messages to the configured model.
- Supports single-turn prompts and caller-supplied multi-message conversation history.
- Reads the assistant text from `choices[0].message.content`.
- Supports local loopback endpoints over HTTP and remote endpoints over HTTPS.
- Adds a Bearer authorization header only when an API key is configured.
- Honors request cancellation and propagates unsuccessful HTTP status codes.
- Does not log prompts, responses, endpoint credentials, or API keys.

The provider is stateless: callers must retain conversation history and include the messages needed for each next response. Streaming, tool calls, automatic retries, and provider-specific usage metadata are not implemented by this initial version.

## Endpoint requirements

Pass the complete Chat Completions endpoint URI, for example:

- Local Ollama-compatible endpoint: `http://127.0.0.1:11434/v1/chat/completions`
- Remote endpoint: `https://api.example.com/v1/chat/completions`

For safety, remote plain-HTTP endpoints are rejected. Plain HTTP is allowed only for loopback addresses. Do not embed credentials in the endpoint URI.

## Example

Create and manage the `HttpClient` using the application's dependency-injection or HTTP-client lifetime strategy:

```csharp
using Nova.Core.AI;

var endpointValue = Environment.GetEnvironmentVariable("NOVA_AI_ENDPOINT")
    ?? "http://127.0.0.1:11434/v1/chat/completions";

var modelValue = Environment.GetEnvironmentVariable("NOVA_AI_MODEL")
    ?? "your-local-model";

var apiKey = Environment.GetEnvironmentVariable("NOVA_AI_API_KEY");

var provider = new OpenAiCompatibleProvider(
    httpClient,
    new Uri(endpointValue),
    modelValue,
    apiKey);

var conversation = new AiRequest(
[
    new AiMessage("system", "You are NOVA, a helpful personal assistant."),
    new AiMessage("user", "What is a model provider?"),
    new AiMessage("assistant", "A model provider hosts or runs an AI model."),
    new AiMessage("user", "Can it run locally?")
]);

var response = await provider.GenerateAsync(conversation);

Console.WriteLine(response.Text);
```

The example reads configuration from environment variables and deliberately contains no real credentials. For local runtimes that do not require authentication, leave `NOVA_AI_API_KEY` unset.

## Validation

Automated tests use a stub HTTP handler. They verify conversation-message serialization, authorization-header handling, response parsing, rejection of remote plain HTTP, and unsuccessful or malformed responses without making network calls. Request tests also verify message validation and that callers cannot mutate the request by changing the original input collection.

See [Development Setup](../DEVELOPMENT_SETUP.md) for build and test commands.
