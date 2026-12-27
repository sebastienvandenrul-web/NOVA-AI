# ADR-0002: Preserve provider flexibility

- **Status:** Accepted
- **Date:** 2026-12-27

## Context

NOVA is intended to support local models and multiple external AI providers. Introducing a managed local runtime must not remove existing integrations or lock the application to a single provider.

## Decision

Keep provider integrations available behind explicit abstractions and configuration. The bundled Ollama runtime is an additional managed option, not a replacement for external Ollama endpoints or other AI providers.

## Consequences

Provider capabilities may differ. The abstraction should expose common operations while allowing provider-specific capabilities to remain discoverable and testable. Configuration and error reporting must identify which provider and endpoint are in use without exposing credentials.
