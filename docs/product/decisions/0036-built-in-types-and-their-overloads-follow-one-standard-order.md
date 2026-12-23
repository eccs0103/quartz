---
status: deprecated
date: 2026-12-10
supersedes: [0021]
---

# Built-in types and their overloads follow one standard order

## Context

Ended 2026-12-17: the order is a method for writing the built-in types, not a product promise.

## Decision

- Types follow one order everywhere: `Any`, `Null`, `Nullable`, `Boolean`, `Number`, `Character`, `String`, `Sequence`, `ImmutableArray`, `Array`, `Function`, `Type`, `Template`, `Iterator`.
- All overloads of one operation stand together, fewer arguments first; with the same count, their parameter types follow the order of types.
- An operation with many values takes a `Sequence` or an `ImmutableArray`, never a growing list of overloads.
