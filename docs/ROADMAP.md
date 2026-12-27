# NOVA AI — Roadmap

> [!WARNING]
> **NOVA AI IS STILL IN DEVELOPMENT.** This roadmap describes planned work, not completed functionality or a release commitment. Items are marked complete only when their evidence is present in the repository.

This roadmap records the intended workstreams. It is not a release promise; phases and completion status must be updated only when evidence supports the change.

## Foundation

- [x] Create the public project repository.
- [x] Add the project overview and initial architecture documentation.
- [x] Add contribution and security guidance.
- [x] Add GitHub issue templates.
- [x] Add .NET solution structure, build conventions, and Windows CI workflow.
- [x] Verify the initial solution restore, build, and test workflow in GitHub Actions.
- [x] Select and add Apache License 2.0 (`Apache-2.0`).
- [ ] Publish a first versioned development release after the first functional slice is validated.

## Workstream 1 — Core architecture

- [x] Define initial provider-neutral AI request and response contracts.
- [x] Define the initial local model-runtime lifecycle contract.
- [x] Define validated conversation-message and request-history contracts.
- [x] Implement an in-memory chat session with ordered requests and failure rollback.
- [ ] Define service boundaries and configuration ownership in code.
- [ ] Establish structured diagnostics and error handling.
- [ ] Add automated tests for startup, shutdown, and service registration.

## Workstream 2 — Runtime & Model Infrastructure

- [ ] Audit the existing local Ollama client and process management.
- [ ] Preserve external Ollama connections and other AI providers.
- [ ] Implement managed bundled Ollama runtime installation and lifecycle.
- [ ] Validate versioning, updates, crash recovery, and resource management.
- [ ] Implement and test secure local IPC access controls before dependent phases are marked complete.

## Workstream 3 — AI providers and NOVA Native

- [x] Implement the initial non-streaming OpenAI-compatible Chat Completions provider.
- [x] Support caller-supplied multi-message conversation history.
- [ ] Add provider capability negotiation and streaming with cancellation and partial-response handling.
- [ ] Add provider-specific integration tests against supported local runtimes.
- [ ] Specify NOVA Native model goals and evaluation criteria.
- [ ] Design and version the NOVA Native tokenizer.
- [ ] Define architecture and training data governance.
- [ ] Build reproducible training and evaluation pipelines.
- [ ] Train from independently initialized weights.
- [ ] Track checkpoints, datasets, compute requirements, and reproducibility.

## Workstream 4 — Memory & Brains

- [ ] Define memory schemas and privacy classifications.
- [ ] Implement inspectable search and retrieval.
- [ ] Provide user controls for edit, delete, and export.
- [ ] Test retention, isolation, provenance, and prompt-injection resistance.

## Workstream 5 — Voice & Avatar

- [ ] Integrate speech-to-text and text-to-speech abstractions.
- [ ] Implement push-to-talk and activation feedback.
- [ ] Add wake-word support with clear privacy controls.
- [ ] Integrate lip-sync and expressive avatar behaviour.
- [ ] Test latency, interruption, echo handling, and device failure.

## Workstream 6 — Agents, workflows, MCP & plugins

- [ ] Define tool and plugin manifests.
- [ ] Implement permission and approval policies.
- [ ] Add workflow observability, cancellation, and recovery.
- [ ] Test malformed or malicious tool responses and permission-bypass attempts.

## Workstream 7 — Windows Desktop & distribution

- [x] Add an initial WPF chat surface backed by the core chat session.
- [x] Configure the first provider through environment variables rather than committed credentials.
- [ ] Add configuration UI and secure OS-backed secret storage.
- [ ] Add conversation persistence with explicit retention and deletion controls.
- [ ] Stabilize the desktop shell and service integration.
- [ ] Define installer, update, and rollback behaviour.
- [ ] Validate packaging and clean-machine installation.
- [ ] Document supported hardware and operating systems.

## Completion criteria

A workstream is complete only when its acceptance criteria, automated tests, security checks, and documentation are reviewed. Planned architecture is not implementation evidence.
