---
status: accepted
date: 2026-12-03
related: [0061, 0070]
---

# The prompt runs a whole program when an empty line ends it

## Context

The prompt ran every line as a whole program. A program opens with imports and holds its code inside operations, so one line could almost never run.

## Decision

- Lines are collected until an empty line, then run as one program that starts at `Developer.main()`.
- Each program starts with nothing declared.
- A script that cannot be read is reported once, with the reason.
