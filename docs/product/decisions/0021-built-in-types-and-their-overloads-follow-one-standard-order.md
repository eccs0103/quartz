---
status: superseded by 0036
date: 2026-12-02
decision-makers: project author
---

# Built-in types and their overloads follow one standard order

## Context and Problem Statement

Quartz lists its types and operations in `--header` files and documentation. When every list uses its own order, a reader cannot guess where to look for a type, or which shapes of an operation exist.

## Considered Options

1. One standard order, simple to complex, used everywhere
2. The order in which each part was added

## Decision Outcome

Chosen option: "One standard order", because a reader learns it once and finds everything by it.

The order of types: `Any`, `Null`, `Nullable`, `Boolean`, `Number`, `Character`, `String`, `Sequence`, `Array`, `Function`, `Type`, `Template`, `Iterator`. Data types come first, then the types about operations and types, then tools that hold no values.

The order of overloads: all shapes of one operation stand together; fewer arguments first; with the same count, the parameter types follow the order of types, from left to right; the element type of a template counts as `Any`.

An operation with many values takes a `Sequence` or an `Array`, never a growing list of overloads with three, four or more arguments.

### Consequences

- Good, because `--header` reads the same way for every type: `write()` before `write(Any)`, `min(Sequence<Number>)` before `min(Array<Number>)`.
- Good, because a new operation has a clear place.
- Bad, because operations taking many values need the values packed in an array or a sequence first.

### Confirmation

`--header` writes the types in the order above, and each operation's overloads together in the order above.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
