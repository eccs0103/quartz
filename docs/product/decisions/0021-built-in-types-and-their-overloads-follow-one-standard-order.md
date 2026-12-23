---
status: superseded by 0036
date: 2026-12-02
---

# Built-in types and their overloads follow one standard order

## Decision

- Types follow one order everywhere: `Any`, `Null`, `Nullable`, `Boolean`, `Number`, `Character`, `String`, `Sequence`, `Array`, `Function`, `Type`, `Template`, `Iterator`.
- All overloads of one operation stand together, fewer arguments first; with the same count, their parameter types follow the order of types.
- An operation with many values takes a `Sequence` or an `Array`, never a growing list of overloads.
