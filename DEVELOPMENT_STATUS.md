# NOVA AI — Development Status

> [!WARNING]
> **NOVA AI IS A WORK IN PROGRESS. IT IS NOT FINISHED OR PRODUCTION-READY.**
>
> This repository documents an active development project. It must not be presented as a completed application, stable release, or fully implemented AI assistant.

## Overall status

- **Project state:** Active development
- **Release status:** No stable public release
- **Production readiness:** Not established
- **Repository maturity:** Initial codebase foundation and project documentation
- **Implementation status:** Early scaffolding; core functionality remains to be developed and validated

The presence of a design, architecture document, roadmap item, interface, or project file does not prove that the corresponding feature has been implemented.

## What currently exists in this repository

- Project overview, architecture documentation, roadmap, and architecture decision records.
- Agent/contributor instructions in `AGENTS.md`.
- A .NET 10 solution containing a core library, a WPF desktop host, and a core test project.
- Initial provider-neutral AI request/response contracts.
- Initial local model runtime lifecycle contracts.
- A minimal WPF development shell that displays an explicit work-in-progress notice.
- A small initial unit-test suite for AI request validation.
- A GitHub Actions workflow intended to restore, build, and test the solution on Windows.
- Contribution and security guidance, issue templates, and a baseline Git ignore configuration.

These are starter scaffolding and contracts. They do not constitute a complete NOVA application.

## What is not being claimed

This repository does not currently claim that:

- A complete NOVA desktop assistant is available.
- The WPF shell provides chat or model inference.
- Any AI provider implementation is integrated in this new codebase.
- The bundled Ollama runtime manager is implemented.
- NOVA Native is trained or ready for use.
- Voice, avatar, vision, memory, agents, or plugins are implemented.
- Named Pipe transport is secure or validated.
- Installers, updates, or release packages are complete.
- The solution or tests have passed a local build or CI run unless a successful run is linked and recorded.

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
