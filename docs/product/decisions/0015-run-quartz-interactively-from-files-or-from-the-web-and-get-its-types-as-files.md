---
status: superseded by 0016
date: 2026-11-30
supersedes: [0009]
---

# Run Quartz interactively, from files or from the web, and get its types as files

## Decision

- With no arguments, Quartz opens a prompt; with scripts, from a disk path or a web address, it runs them.
- `--header` writes the built-in types into the current folder: one file for the types that need no import, and one for each module.
