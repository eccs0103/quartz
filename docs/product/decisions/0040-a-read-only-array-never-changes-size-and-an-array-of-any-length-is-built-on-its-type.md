---
status: superseded by 0067
date: 2026-12-10
supersedes: [0037]
---

# A read-only array never changes size, and an array of any length is built on its type

## Context

The read-only array still had `resize`: an array that cannot change, with an operation that promises a change.

## Decision

- No array changes its size; `resize` is gone. `Array<Type>.filled(length, value)` builds an array of any length.
- `ImmutableArray<Type>` can be read and searched; `Array<Type>` is one that can also change; a text is an `ImmutableArray<Character>`.
- An array has no `+`; a text keeps it.
- An operation that only reads takes the read-only type, so it accepts texts and arrays alike.
- A search stops at its first match.
