---
status: superseded by 0027
date: 2026-11-30
supersedes: [0015]
---

# Quartz runs one script and its main

## Context

Several scripts given at once shared one workspace, so two scripts with their own `main` could not run together.

## Decision

- Exactly one script is given, from a disk path or a web address, and its `main` runs. Another file joins only when a script imports it.
- `--header` writes the built-in types into the current folder, one file per module.
- Anything else opens the prompt.
