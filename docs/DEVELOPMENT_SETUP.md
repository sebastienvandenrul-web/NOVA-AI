# Development Setup

> **Status:** Initial setup instructions for the development-stage codebase. They may change as the project evolves.

## Requirements

- Windows 10 or Windows 11.
- .NET 10 SDK.
- Visual Studio 2022 with the .NET desktop development workload, or another editor with the .NET SDK installed.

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

## Run the WPF desktop shell

```powershell
dotnet run --project src/Nova.Desktop/Nova.Desktop.csproj
```

The current desktop project is only an initial shell. It is not a functional AI assistant and does not yet connect to a model provider or local runtime.

## Notes

- The WPF project targets Windows.
- The core library targets .NET 10.
- The initial tests cover only a small core contract. They do not validate runtime management, provider integrations, IPC security, or end-to-end assistant behaviour.
- Do not add credentials or private configuration to the repository.
