# NOVA AI — Development Status

> [!WARNING]
> **NOVA AI IS A WORK IN PROGRESS. IT IS NOT FINISHED OR PRODUCTION-READY.**
>
> This repository documents an active development project. It must not be presented as a completed application, stable release, or fully implemented AI assistant.

## Overall status

- **Project state:** Active development
- **Release status:** No stable public release
- **Production readiness:** Not established
- **Repository maturity:** Early codebase foundation with one provider implementation
- **Implementation status:** Core contracts and an initial provider slice are implemented; desktop assistant functionality remains to be developed and validated

The presence of a design, architecture document, roadmap item, interface, or project file does not prove that the corresponding feature has been implemented.

## What currently exists in this repository

- Project overview, architecture documentation, roadmap, and architecture decision records.
- Contributor instructions, contribution guidance, security policy, and GitHub issue templates.
- A .NET 10 solution containing a core library, a WPF desktop host, and a core test project.
- Provider-neutral AI request, response, and conversation-message contracts.
- An OpenAI-compatible Chat Completions provider supporting local loopback HTTP and remote HTTPS endpoints.
- Caller-supplied multi-message conversation history for the initial provider.
- Tests for request validation, conversation-history serialization, authorization-header handling, HTTP errors, malformed responses, and insecure remote HTTP rejection.
- Initial local model-runtime lifecycle contracts.
- A minimal WPF development shell that displays an explicit work-in-progress notice.
- A GitHub Actions workflow that restores, builds, and tests the solution on Windows with .NET 10.

The latest recorded CI run for the current provider implementation completed successfully: [GitHub Actions run 8](https://github.com/sebastienvandenrul-web/NOVA-AI/actions/runs/52177618398).

These components are an early development foundation. They do not constitute a complete NOVA application.

## What is not being claimed

This repository does not currently claim that:

- A complete NOVA desktop assistant is available.
- The WPF shell provides a chat interface or model inference.
- A production-ready provider registry or application orchestration layer exists.
- The bundled Ollama runtime manager is implemented.
- NOVA Native is trained or ready for use.
- Voice, avatar, vision, memory, agents, or plugins are implemented.
- Streaming, tool calls, or provider-specific usage metadata are implemented by the initial provider.
- Named Pipe transport is secure or validated.
- Installers, updates, or release packages are complete.
- The project is widely adopted or production-ready.

## Status definitions

| Status | Meaning |
|---|---|
| Planned | Described as intended work; implementation may not have started. |
| In progress | Actively being implemented. |
| Implemented | Code has been written, but validation may remain outstanding. |
| Validated | Relevant behaviour has passed documented, repeatable tests. |
| Released | Included in a named and versioned public release. |
| Blocked | Work cannot proceed until a documented dependency or issue is resolved. |

## Updating this document

Update this file when meaningful implementation or validation milestones are reached. Status changes should be evidence-based and linked to relevant commits, tests, build artifacts, or release records where possible.

Do not mark a component as validated based only on a successful compile or an architectural plan. Record known limitations and unresolved blockers.

## Important notice for users and contributors

NOVA is under active development. Interfaces, architecture, APIs, configuration formats, and behaviour may change. Do not rely on this repository as a stable product or deploy it in production. Use experimental code only with appropriate caution and never provide it with secrets or sensitive data unless the relevant security controls have been implemented and reviewed.
