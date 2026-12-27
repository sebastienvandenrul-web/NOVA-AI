# ADR-0003: NOVA Native is a first-party model effort

- **Status:** Accepted direction
- **Date:** 2026-12-27

## Context

NOVA's long-term direction includes a model developed as part of the NOVA project rather than only wrapping existing model providers.

## Decision

NOVA Native is intended to be trained from independently initialized weights, with a project-owned tokenizer, architecture decisions, training pipeline, evaluation process, and model weights.

## Consequences

This requires explicit dataset governance, reproducible training, compute planning, evaluation benchmarks, checkpoint management, and model documentation. Existing open-source technologies may be used as infrastructure where appropriate, but they do not replace the first-party model objective.

## Scope note

This record does not select a final architecture, dataset, parameter count, training corpus, or release date. Those require separate technical investigation and documented decisions.
