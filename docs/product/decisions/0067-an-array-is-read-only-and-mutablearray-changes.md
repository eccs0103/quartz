---
status: accepted
date: 2026-12-21
decision-makers: project author
---

# An array is read-only, and `MutableArray` is the one that changes

## Context and Problem Statement

`[1, 2, 3]` made an array anyone could change, and a separate `ImmutableArray` was the read-only one. Read-only is the safer default, and the type that can change should be the one that says so.

## Considered Options

1. `Array` changes, `ImmutableArray` does not (as before)
2. `Array` is read-only; `MutableArray` is the one that changes

## Decision Outcome

Chosen option: "`Array` is read-only; `MutableArray` is the one that changes".

- A written array, `[1, 2, 3]`, is an `Array`: it can be read, searched and sliced, never changed.
- A `MutableArray<Type>` changes its elements, `values[0] : 5`, and sorts, reverses, fills and swaps them. It is an `Array` too, so it goes wherever an `Array` is taken.
- `MutableArray<Type>.filled(length, value)` builds one of any length; `MutableArray<Type>.copy(values)` copies an `Array`, so a written array can be sorted.
- A text is a read-only array of characters; nothing changes an array's size; an array has no `+`, a text keeps it.

### Consequences

- Good, because what can change is marked, and a value handed to an operation stays as it was unless its type says otherwise.
- Bad, because every script that changed a written array breaks and needs `MutableArray<Type>.copy`.

### Confirmation

`numbers Array<Number> : [5, 1];` then `numbers[0] : 9;` is refused; `MutableArray<Number>.copy([5, 1])` sorts to `[1, 5]`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Supersedes [0040](0040-a-read-only-array-never-changes-size-and-an-array-of-any-length-is-built-on-its-type.md).
- `copy` is not `from`: `from` is a word of the language.
