# Security Policy

Security is a core design requirement for NOVA, especially because the assistant may interact with local files, models, tools, plugins, and desktop applications.

## Reporting a vulnerability

Please do not disclose exploitable vulnerabilities in public issues or pull requests. Contact the repository owner privately through GitHub to coordinate a responsible disclosure. Include:

- A concise description and impact.
- Affected component, version, or commit if known.
- Reproduction steps or a proof of concept that does not expose real user data.
- Any suggested mitigation.

Allow time for investigation and a coordinated fix before public disclosure.

## Secret handling

Never commit:

- API keys, access tokens, passwords, private keys, or certificates.
- Personal data, private logs, or unredacted diagnostic bundles.
- Local environment files such as `.env`.
- Provider credentials or private endpoint configuration.

Use environment variables or an appropriate OS-backed secret store. Example configuration must contain placeholders only.

## Security engineering expectations

- Apply least privilege to tools, plugins, agents, and process communication.
- Validate and authorize requests at trust boundaries.
- Treat model output, retrieved content, and plugin responses as untrusted input.
- Keep secrets out of logs, telemetry, crash reports, and prompts unless strictly required.
- Use explicit user consent for consequential external actions.
- Test access controls and failure cases, not only successful flows.
- Document known limitations and unresolved security blockers.

## Scope and support

This policy covers code and assets maintained in this repository. Supported versions and a formal disclosure address may be added as the project matures.
