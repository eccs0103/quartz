---
status: superseded by 0064
date: 2026-12-17
---

# An error names the line to fix and shows the way it came

## Context

A refusal such as `5.clamp(3, 1)` is thrown inside a built-in module, and the user must still see their own line, with no rule that treats built-in code differently from script code.

## Decision

- A marked operation reports its own errors at the line that called it; the mark passes up through marked callers.
- `main` cannot carry the mark, and an operation that replaces a marked one does not inherit it.
- Every error prints the calls that led to it, outermost first; the last line is the message with its place.
