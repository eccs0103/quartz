---
status: deprecated
date: 2026-12-10
decision-makers: project author
---

# Built-in types and their overloads follow one standard order

## Context and Problem Statement

[0021](0021-built-in-types-and-their-overloads-follow-one-standard-order.md) fixed one order for the built-in types and their overloads. The read-only array of [0035](0035-texts-and-arrays-share-a-read-only-array.md) is a new built-in type and needs its place in that order.

## Considered Options

1. Right before `Array`: the parent next to its child
2. Right before `String`: the parent before its first child

## Decision Outcome

Chosen option: "right before `Array`".

The order of types: `Any`, `Null`, `Nullable`, `Boolean`, `Number`, `Character`, `String`, `Sequence`, `ImmutableArray`, `Array`, `Function`, `Type`, `Template`, `Iterator`. Data types come first, then the types about operations and types, then tools that hold no values.

The order of overloads is unchanged: all shapes of one operation stand together; fewer arguments first; with the same count, the parameter types follow the order of types, from left to right; the element type of a template counts as `Any`.

An operation with many values takes a `Sequence` or an `ImmutableArray`, never a growing list of overloads with three, four or more arguments.

### Consequences

- Good, because `--header` still reads the same way for every type.
- Bad, because operations taking many values need the values packed in an array or a sequence first.

### Confirmation

`--header` writes the types in the order above, and each operation's overloads together in the order above.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Ended 2026-12-17: the standard order is the author's own ordering method for writing the built-ins, not a product promise (owner, in conversation, local)
