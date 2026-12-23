---
status: accepted
date: 2026-12-04
related: [0033, 0034]
---

# `a != b` is `!(a = b)`, and equality cannot be overridden

## Context

`!=` was an operation of its own. A type may later override `!`, and `!=` must stay correct then.

## Decision

- `a != b` runs `=` on the two values, then `!` on the result: `nan != nan` gives `false`.
- `=` cannot be overridden.
- A type that overrides `!` is honoured by `!=` too.
