---
status: accepted
date: 2026-12-07
related: [0031]
---

# `a <= b` is `(a < b) or (a = b)`

## Context

`<=` and `>=` were operations of their own, as `!=` was.

## Decision

- `a <= b` runs `<`, and only when that is not `true` runs `=`; `a >= b` does the same with `>`.
- `a <= b` is allowed exactly when `a < b` is; a refusal names `<`.
- A type that overrides `<` or `>` is honoured by `<=` and `>=` too.
- `nan <= nan` gives `true`.
