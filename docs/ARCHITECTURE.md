# NOVA AI — Architecture Overview

> [!WARNING]
> **This is an evolving design document for a project that is still in development.** It describes intended architecture and technical direction. It does not mean that the described components have been implemented, integrated, tested, or released.


## 1. Purpose

NOVA is designed as a modular personal assistant. Its architecture must allow conversational intelligence, local and remote model providers, memory, voice, tools, agents, and desktop capabilities to evolve without becoming one tightly coupled application.

This document describes the intended architecture, not a claim that every subsystem has been implemented.

## 2. High-level layers

```text
┌─────────────────────────────────────────────────────────┐
│                    User Experiences                      │
│          Windows Desktop · Voice · Avatar · UI            │
├─────────────────────────────────────────────────────────┤
│                 Assistant Orchestration                  │
│       Conversation · Context · Tasks · Agent Runtime      │
├─────────────────────────────────────────────────────────┤
│                   Capability Services                    │
│    Memory · Tools · Plugins · Voice · Vision · Files      │
├─────────────────────────────────────────────────────────┤
│                Model & Provider Abstraction              │
│   NOVA Native · Bundled Ollama · External Providers       │
├─────────────────────────────────────────────────────────┤
│              Runtime & Infrastructure                    │
│   Process Lifecycle · Hardware · Storage · Diagnostics    │
├─────────────────────────────────────────────────────────┤
│                Security & Privacy Controls                │
│    Identity · Permissions · Secrets · Audit · Policies    │
└─────────────────────────────────────────────────────────┘
```

Security is cross-cutting: each layer must enforce its own trust boundaries rather than relying only on the UI.

## 3. Core subsystems

### NOVA Core

Owns application startup, configuration, service registration, orchestration, shared contracts, and orderly shutdown. It should not contain provider-specific business logic.

### Model abstraction

Provides a consistent interface for model capabilities while retaining provider-specific options where necessary. Provider integrations must remain independently configurable.

### Runtime & Model Infrastructure

Responsible for detecting, installing or locating, starting, monitoring, stopping, and updating supported local runtimes. The selected first-phase direction is a NOVA-managed bundled Ollama runtime, while external Ollama endpoints and other providers remain supported.

Runtime management must account for process ownership, version compatibility, resource limits, cancellation, crash recovery, and safe updates. Security controls for local inter-process communication must be implemented and tested before affected functionality is considered complete.

### NOVA Native

A first-party model effort with an independently developed tokenizer, architecture decisions, training pipeline, evaluation process, and weights initialized independently. It is a longer-term workstream and must not be confused with the Ollama runtime integration.

### Memory & Brains

Provides user-controlled memory storage, indexing, retrieval, inspection, editing, deletion, and export. Memory records should carry provenance and privacy classification. Retrieval must treat stored content as data, not executable instructions.

### Voice & Avatar

Coordinates speech input, speech output, push-to-talk, optional wake-word detection, avatar animation, lip synchronization, and expressive behaviour. Audio capture and activation states must be visible and controllable.

### Agents & Workflows

Executes multi-step tasks through explicit plans, scoped tools, observable state, cancellation, and approval gates for consequential actions. Agents must not bypass plugin permissions.

### MCP & Plugins

Exposes external capabilities through versioned contracts and explicit permission declarations. Plugin output is untrusted. Credentials must be isolated from model-visible context wherever possible.

### Windows Desktop

Hosts the initial desktop experience and packaging lifecycle. The desktop shell should remain separate from reusable core services so future platforms can reuse them.

## 4. Data and trust boundaries

- User input, files, web pages, model output, plugin responses, and retrieved memory are untrusted.
- Tool calls require schema validation, authorization, and bounded execution.
- Secrets are stored outside source control and should not be placed in prompts or logs.
- Local IPC must authenticate the caller and enforce OS-level access controls.
- Destructive or externally visible actions require an appropriate confirmation policy.
- Diagnostic data must be redacted and opt-in where it may contain user content.

## 5. Design constraints

- Preserve current AI provider integrations while native infrastructure is developed.
- Do not silently replace the existing Ollama client or process management without investigation and compatibility tests.
- Keep model downloads and model weights separately managed; they are not assumed to ship with the application.
- Prefer small, testable services with explicit interfaces.
- Record significant architectural choices in `docs/decisions/`.

## 6. Validation

Each subsystem should define unit, integration, and failure-mode tests. Runtime and security work additionally requires tests for unauthorized access, process crashes, interrupted updates, malformed requests, and privilege boundaries.
