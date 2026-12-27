# NOVA AI — Roadmap

> [!WARNING]
> **NOVA AI IS STILL IN DEVELOPMENT.** This roadmap describes planned work, not completed functionality or a release commitment. Most listed implementation tasks remain to be done unless explicitly marked otherwise with evidence.


This roadmap records the intended workstreams. It is not a release promise; phases and completion status must be updated only when evidence supports the change.

## Foundation

- [x] Create public project repository.
- [x] Add project overview and initial architecture documentation.
- [ ] Establish issue templates and contribution workflow.
- [ ] Add build conventions and continuous integration after the first source project is selected.

## Workstream 1 — Core architecture

- Define service boundaries and shared contracts.
- Define configuration and lifecycle ownership.
- Establish structured diagnostics and error handling.
- Add automated tests for startup, shutdown, and service registration.

## Workstream 2 — Runtime & Model Infrastructure

- Audit the existing local Ollama client and process management.
- Preserve external Ollama connections and other AI providers.
- Implement managed bundled Ollama runtime installation and lifecycle.
- Validate versioning, updates, crash recovery, and resource management.
- Implement and test secure local IPC access controls before dependent phases are marked complete.

## Workstream 3 — NOVA Native

- Specify model goals and evaluation criteria.
- Design and version the tokenizer.
- Define architecture and training data governance.
- Build reproducible training and evaluation pipelines.
- Train from independently initialized weights.
- Track checkpoints, datasets, compute requirements, and reproducibility.

## Workstream 4 — Memory & Brains

- Define memory schemas and privacy classifications.
- Implement inspectable search and retrieval.
- Provide user controls for edit, delete, and export.
- Test retention, isolation, provenance, and prompt-injection resistance.

## Workstream 5 — Voice & Avatar

- Integrate speech-to-text and text-to-speech abstractions.
- Implement push-to-talk and activation feedback.
- Add wake-word support with clear privacy controls.
- Integrate lip-sync and expressive avatar behaviour.
- Test latency, interruption, echo handling, and device failure.

## Workstream 6 — Agents, workflows, MCP & plugins

- Define tool and plugin manifests.
- Implement permission and approval policies.
- Add workflow observability, cancellation, and recovery.
- Test malicious or malformed tool responses and permission bypass attempts.

## Workstream 7 — Windows Desktop & distribution

- Stabilize the desktop shell and service integration.
- Define installer, update, and rollback behaviour.
- Validate packaging and clean-machine installation.
- Document supported hardware and operating systems.

## Completion criteria

A workstream is complete only when its acceptance criteria, automated tests, security checks, and documentation are reviewed. Planned architecture is not implementation evidence.
