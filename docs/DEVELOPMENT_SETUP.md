# Development Setup

> **Status:** Initial setup instructions for the development-stage codebase. They may change as the project evolves.

## Requirements

- Windows 10 or Windows 11.
- .NET 10 SDK.
- Visual Studio 2022 with the .NET desktop development workload, or another editor with the .NET SDK installed.
- An OpenAI-compatible Chat Completions endpoint and an available model.

## Clone

```powershell
git clone https://github.com/sebastienvandenrul-web/NOVA-AI.git
cd NOVA-AI
```

## Restore, build, and test

```powershell
dotnet restore NOVA.sln
dotnet build NOVA.sln --configuration Debug
dotnet test NOVA.sln --configuration Debug
```

## Configure a local provider

For a local Ollama-compatible endpoint, set the endpoint and the name of a model that is already available in your runtime:

```powershell
$env:NOVA_AI_ENDPOINT = "http://127.0.0.1:11434/v1/chat/completions"
$env:NOVA_AI_MODEL = "your-installed-model"
```

For a remote provider, use its HTTPS Chat Completions endpoint and configure its key separately:

```powershell
$env:NOVA_AI_ENDPOINT = "https://api.example.com/v1/chat/completions"
$env:NOVA_AI_MODEL = "your-model"
$env:NOVA_AI_API_KEY = "your-api-key"
```

Do not commit real API keys, endpoint credentials, or personal environment files.

## Run the Windows desktop chat

```powershell
dotnet run --project src/Nova.Desktop/Nova.Desktop.csproj
```

The current WPF shell provides an initial chat interface. It reads `NOVA_AI_ENDPOINT`, `NOVA_AI_MODEL`, and the optional `NOVA_AI_API_KEY` from the process environment. If the required endpoint or model is missing, the UI displays setup guidance and keeps sending disabled.

The chat session retains conversation history in memory while the application is open. It does not currently save conversations to disk. The first provider supports non-streaming OpenAI-compatible Chat Completions requests only.

## Notes

- The WPF project targets Windows.
- The core library targets .NET 10.
- Local HTTP is allowed only for loopback endpoints; remote endpoints must use HTTPS.
- The initial tests use stub providers and HTTP handlers. They do not require a live model server.
- The tests do not validate bundled runtime management, IPC security, voice, memory persistence, agents, or plugin execution.
- Do not add credentials or private configuration to the repository.
