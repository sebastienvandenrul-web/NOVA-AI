# NOVA AI

[![NOVA CI](https://github.com/sebastienvandenrul-web/NOVA-AI/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/sebastienvandenrul-web/NOVA-AI/actions/workflows/ci.yml) [![License: Apache 2.0](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](LICENSE)

[![NOVA CI](https://github.com/sebastienvandenrul-web/NOVA-AI/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/sebastienvandenrul-web/NOVA-AI/actions/workflows/ci.yml)

> [!WARNING]
> **NOVA AI IS NOT FINISHED. THIS PROJECT IS CURRENTLY IN THE DEVELOPMENT STAGE.**
>
> NOVA is an ongoing work in progress. It is not a completed product, not a production-ready application, and not an officially released stable version. Features, systems, interfaces, and capabilities described in this repository may be planned, experimental, partially implemented, or not implemented yet. Nothing should be considered finished unless its implementation and validation are explicitly documented.

**NOVA — Personal AI Assistant** is a long-term project to build a modular, cross-platform personal AI assistant that can understand, communicate, remember, and help users act across their digital environment.

NOVA is intended to combine conversational intelligence with voice, vision, memory, tools, agents, and desktop integration. The project aims to develop a first-party **NOVA Native** model and runtime while retaining support for external providers where useful.

## Current development status

**Development stage: Active / Work in Progress (WIP)**

The repository is being built incrementally. It contains an initial Windows desktop chat experience and a provider integration, but it does **not** contain a finished NOVA application or a complete implementation of the systems described below.

- No stable public release is available.
- No production-readiness claim is made.
- Planned features are not necessarily implemented.
- Architecture documents describe intended direction, not proof of working functionality.
- Implementation and validation status must be updated as development progresses.

See [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md) for the status policy and [the roadmap](docs/ROADMAP.md) for planned work.

## Vision

NOVA should become an assistant that can:

- **Understand:** work with text and, over time, audio and visual input.
- **Communicate:** respond naturally through text and speech, with an expressive avatar.
- **Remember:** maintain user-controlled, inspectable long-term memory.
- **Act:** use permissioned tools, plugins, and workflows to help complete tasks.
- **Run flexibly:** support consumer desktops first, with a path to more powerful local and cloud hardware.
- **Respect privacy:** make data handling, permissions, and security boundaries explicit.

## Core development areas

| Area | Scope |
|---|---|
| NOVA Core | Application orchestration, shared contracts, configuration, and lifecycle |
| Native AI | First-party model architecture, tokenizer, training pipeline, evaluation, and weights |
| Runtime & Model Infrastructure | Model discovery, loading, process lifecycle, resource management, and provider abstraction |
| Memory & Brains | Searchable memory, retrieval, user controls, data export, and memory policies |
| Voice & Avatar | Speech recognition, speech synthesis, push-to-talk, wake word, lip-sync, and expression |
| Agents & Workflows | Task planning, execution, tool routing, and observable workflow state |
| MCP & Plugins | Extensible integrations with explicit permissions and capability boundaries |
| Windows Desktop | Desktop shell, installation, updates, and user experience |
| Security & Privacy | Threat modelling, secrets handling, access control, auditability, and safe defaults |

These are development areas and intended capabilities. Their inclusion in this table does not mean they are already available.

## Architectural principles

1. **Preserve existing functionality.** New infrastructure must not silently remove existing providers or working integrations.
2. **Provider flexibility.** External AI providers remain supported alongside local and first-party NOVA components.
3. **Native model direction.** NOVA Native is intended to be trained from independently initialized weights, with its own tokenizer, architecture decisions, training pipeline, and model weights.
4. **Local-first where practical.** Prefer local processing when it meets the user's needs, while allowing explicitly configured cloud services.
5. **Explicit permissions.** Tools and agents must operate within visible, least-privilege permission boundaries.
6. **Observable operation.** Runtime, model, memory, and workflow states should be diagnosable without exposing secrets.
7. **Incremental validation.** Security-sensitive infrastructure must be tested before it is treated as complete.

## Runtime direction

The current direction for the first native-local-AI phase is to bundle and manage an **Ollama runtime** with NOVA, so users do not need a separate Ollama installation. Existing external Ollama connections and other AI providers are to remain supported. Models are managed separately by the user and are not assumed to be bundled with the application.

This runtime decision is separate from the longer-term NOVA Native model effort. The project does not currently select llama.cpp as its NOVA runtime foundation.

## Implemented code in this repository

The current source includes:

- Provider-neutral AI request, response, and conversation-message contracts.
- An OpenAI-compatible Chat Completions provider for local loopback and remote HTTPS endpoints.
- Caller-supplied multi-message conversation history, with supported system, user, and assistant roles.
- An in-memory chat session that preserves context across turns and rolls back failed requests.
- An initial Windows WPF chat interface configured through process environment variables.
- Unit tests for request validation, history serialization, session behaviour, authentication-header handling, HTTP errors, malformed responses, and endpoint transport validation.

See the [provider integration guide](docs/providers/openai-compatible.md) and [development setup guide](docs/DEVELOPMENT_SETUP.md) for configuration and known limitations. These components are an early development foundation, not a complete assistant.

## Repository layout

```text
NOVA-AI/
├── .github/                 # Issue templates and CI workflows
├── docs/                    # Architecture, provider guides, roadmap, decisions
├── src/                     # Application and library source
├── tests/                   # Automated tests
├── README.md
├── DEVELOPMENT_STATUS.md
├── CONTRIBUTING.md
├── SECURITY.md
└── .gitignore
```

## Getting started

This repository contains an early development foundation. There is not yet a complete application build or supported installation package.

1. Read the [architecture overview](docs/ARCHITECTURE.md).
2. Review the [roadmap](docs/ROADMAP.md).
3. Read the [architecture decisions](docs/decisions/README.md).
4. Review the [development status](DEVELOPMENT_STATUS.md).
5. Follow the [development setup guide](docs/DEVELOPMENT_SETUP.md).
6. Read the [contribution guide](CONTRIBUTING.md) before proposing changes.

Build and test the solution using the commands in the development setup guide. The initial CI workflow runs restore, build, and tests on Windows with .NET 10.

## Security

Never commit API keys, access tokens, passwords, private certificates, personal data, local environment files, or model/provider credentials. Use local secret storage or environment variables and provide safe example configuration files instead.

Please report vulnerabilities privately as described in [SECURITY.md](SECURITY.md).

## Project status terminology

NOVA is an evolving project. Documentation distinguishes between:

- **Planned:** intended work that has not necessarily started.
- **In progress:** currently being implemented.
- **Implemented:** code exists, but may not yet be fully validated.
- **Validated:** behaviour supported by repeatable tests or evidence.
- **Released:** included in a specifically identified public release.

A feature must not be described as complete merely because it appears in the architecture or roadmap.

## License

The original NOVA AI source code and project documentation in this repository are licensed under the **Apache License 2.0**. See [LICENSE](LICENSE) for the complete license text. The SPDX identifier is `Apache-2.0`.

Third-party packages, tools, datasets, model weights, and other externally sourced assets remain subject to their own licenses and terms. The Apache license does not grant rights to use NOVA or third-party trademarks.
