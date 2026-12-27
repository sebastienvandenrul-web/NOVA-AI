# Contributing to NOVA AI

Thank you for your interest in NOVA. This repository is being developed incrementally; clear, reviewable changes are preferred over large, unverified rewrites.

## Before contributing

- Read the [README](README.md), [architecture](docs/ARCHITECTURE.md), and [roadmap](docs/ROADMAP.md).
- Check existing issues and discussions to avoid duplicate work.
- For substantial changes, open an issue first and describe the problem, proposed approach, alternatives, and validation plan.

## License and contributions

The repository's original code and documentation are licensed under the Apache License 2.0. By intentionally submitting a contribution for inclusion, you agree that it is submitted under Apache-2.0, as described in Section 5 of the license, unless a separate written agreement says otherwise. Only submit material that you created or are authorized to contribute, and retain relevant third-party attribution and license notices.

## Development expectations

- Keep changes focused and explain why they are needed.
- Preserve existing user-facing functionality and provider integrations unless an approved decision explicitly changes them.
- Do not claim a feature is complete without tests or other repeatable validation.
- Add or update tests when behaviour changes.
- Document configuration, permissions, failure modes, and migration impact.
- Avoid committing generated binaries, model weights, secrets, or machine-specific files.

## Commit messages

Use concise, descriptive messages. Suggested prefixes:

- `feat:` new functionality
- `fix:` bug fix
- `docs:` documentation
- `test:` tests
- `refactor:` internal restructuring
- `build:` build and packaging
- `security:` security improvements

## Pull requests

A pull request should include:

1. What changed and why.
2. Relevant issue or decision record.
3. How the change was tested.
4. Any security, privacy, compatibility, or migration implications.
5. Screenshots or logs when they materially help review (remove secrets and personal data).

## Security

Do not report vulnerabilities in public issues. Follow [SECURITY.md](SECURITY.md).
