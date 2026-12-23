---
status: superseded by 0040
date: 2026-12-10
supersedes: [0035]
---

# An array has no `+`, and texts and arrays share a read-only array

## Context

`+` on arrays built a new array and copied every element: a hidden cost behind a sign that looks as cheap as `1 + 2`.

## Decision

- An array has no `+`; a text keeps it.
- `ImmutableArray<Type>` can be read and searched; `Array<Type>` is one that can also change; a text is an `ImmutableArray<Character>`.
- An operation that only reads takes the read-only type, so it accepts texts and arrays alike.
- A search stops at its first match.
