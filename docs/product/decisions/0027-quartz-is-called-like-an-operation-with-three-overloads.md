---
status: superseded by 0070
date: 2026-12-03
supersedes: [0016]
---

# Quartz is called like an operation with three overloads

## Context

Quartz guessed what its arguments meant, and a mistyped call silently waited at the prompt.

## Decision

- `quartz` opens the prompt; an empty line runs the program typed so far.
- `quartz --path <path>` runs the `main` of one script, from disk or from a web address.
- `quartz --header` writes the built-in types into the current folder, one file per module.
- Any other call names the three forms and stops with a failure.
