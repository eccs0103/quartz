---
status: deprecated
date: 2025-09-24
decision-makers: project author
---

# One file per platform, nothing else to install

## Context and Problem Statement

Users should not need to set anything up before running a script.

## Considered Options

1. One self-contained program file for each of Windows, macOS and Linux, on x86, x64 and ARM

## Decision Outcome

Chosen option: "one file per platform", inferred from the release build task. Only this option is recorded.

### Consequences

- Good, because a user downloads one file and runs it.
- Bad, because each download is larger than a program that needs a separate runtime.

### Confirmation

Each release offers one runnable file per platform, with no installer.

## More Information

- Confidence: Inferred
- Evidence: `.vscode/tasks.json` publish task: one self-contained file for win-x86, win-x64, win-arm64, osx-x64, osx-arm64, linux-x64, linux-arm, linux-arm64
- Ended 2026-12-17: one file per platform is only how the author publishes, not a product promise (owner, in conversation, local)
