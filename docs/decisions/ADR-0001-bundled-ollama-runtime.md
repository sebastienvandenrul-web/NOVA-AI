# ADR-0001: Bundled Ollama runtime for the first native-local-AI phase

- **Status:** Accepted direction
- **Date:** 2026-12-27

## Context

NOVA already has an Ollama client and process-management functionality. A Windows Store package does not currently include the Ollama runtime, and a complete end-to-end test with a real Ollama server had not been established in the audit context.

Users should not need to install Ollama separately for the managed local-runtime experience.

## Decision

For the first NOVA native-local-AI phase, bundle and manage an Ollama runtime with NOVA. NOVA should be responsible for installing, starting, stopping, and updating the bundled runtime.

## Compatibility requirements

- Continue supporting externally managed Ollama connections.
- Preserve other AI-provider integrations.
- Do not assume model weights are bundled with the application; models remain separately managed by the user.
- Do not replace existing integration behaviour without investigation and regression testing.

## Consequences

The application must handle runtime versioning, installation integrity, process lifecycle, resource usage, failure recovery, and updates. Packaging and licensing obligations must be reviewed before distribution.

## Validation

This decision is a selected direction, not proof of a finished implementation. Runtime lifecycle and security controls require end-to-end tests. Windows Named Pipe access controls were previously identified as a blocker and must be implemented and tested before affected phases are marked complete.
