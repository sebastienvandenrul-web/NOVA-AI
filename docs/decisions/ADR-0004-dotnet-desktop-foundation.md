# ADR-0004: .NET desktop foundation

- **Status:** Accepted direction
- **Date:** 2026-12-27

## Context

NOVA requires a Windows desktop host with reusable application services and a clear separation between user interface, orchestration, providers, and local model runtime infrastructure.

## Decision

Use C# and .NET 10 for the initial Windows desktop foundation, with WPF as the provisional desktop UI. Begin with a modular monolith and in-process orchestration where appropriate. Keep model/provider contracts in a reusable core project.

A separately isolated worker process may be used for local model execution. The worker transport must not be changed to Named Pipes until OS-level access control, client authentication, and unauthorized-client testing are implemented and validated. Standard streams are the last previously validated transport in the earlier technical work.

Python with PyTorch and Hugging Face may be used for model research and training tooling. Inference adapters should remain replaceable.

## Consequences

- The initial solution contains a .NET core library and a WPF desktop host.
- Model catalog/selection and inference execution remain separate responsibilities.
- Runtime lifecycle and provider implementations will be introduced incrementally behind interfaces.
- The initial WPF shell is a development placeholder, not a completed application.
- CI and tests must run before implementation status is promoted to validated.

## Constraints

- Preserve external AI provider support.
- Preserve external Ollama connections while developing the managed bundled Ollama runtime.
- Do not select llama.cpp as NOVA's final inference engine.
- Keep security blockers visible and do not claim unvalidated IPC controls are complete.
