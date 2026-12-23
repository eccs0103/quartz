---
status: accepted
date: 2026-12-21
supersedes: [0040]
related: [0048]
---

# An array is read-only, and `MutableArray` is the one that changes

## Context

`[1, 2, 3]` made an array anyone could change, and a separate `ImmutableArray` was the read-only one.

## Decision

- A written array, `[1, 2, 3]`, is an `Array`: it can be read, searched and sliced, never changed. `numbers[0] : 9;` is refused.
- A `MutableArray<Type>` changes its elements, and sorts, reverses, fills and swaps them. It is an `Array` too, so it goes wherever an `Array` is taken.
- `MutableArray<Type>.filled(length, value)` builds one of any length; `MutableArray<Type>.copy(values)` copies an `Array`.
- No array changes its size.
- A text is a read-only array of characters. An array has no `+`, which would hide a full copy; a text keeps it.
- An operation that only reads takes an `Array`, so it accepts texts too.
- A search stops at its first match.
