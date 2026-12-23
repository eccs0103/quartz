---
status: superseded by 0067
date: 2026-12-10
decision-makers: project author
---

# A read-only array never changes size, and an array of any length is built on its type

## Context and Problem Statement

[0037](0037-an-array-has-no-plus-and-texts-and-arrays-share-a-read-only-array.md) kept `resize` on the read-only array. The name says the array changes length, but it gave a new array and left the old one as it was, so `"ab".resize(3, 'x')` looked like a change to a text, which 0037 refuses. C# `Array.Resize` can use the name only because it replaces the caller's variable, and Quartz has no such parameter. `resize` was also the only way to make an array whose length is known only while the script runs.

## Considered Options

1. Remove `resize`, and build an array of any length on its type: `Array<Type>.filled(length, value)`
2. Remove `resize` and add nothing
3. Keep the operation under a name that says it copies

## Decision Outcome

Chosen option: "remove `resize`, and build an array of any length on its type", because a read-only value must not carry a name that promises a change, and a builder belongs on a type (rule of [0038](0038-built-in-names-are-full-words-and-an-operation-lives-on-the-value-it-acts-on.md)). Everything else of [0037](0037-an-array-has-no-plus-and-texts-and-arrays-share-a-read-only-array.md) stays:

- `ImmutableArray<Type>` can be read and searched: index, length, `contains`, `index_of`, `last_index_of`, `slice`, `for … in`. `slice` stays: it only reads a part.
- `Array<Type>` is an `ImmutableArray<Type>` that can also change: set an element, `reverse`, `sort`, `fill`, `swap`. `Array<Type>.filled(length, value)` builds one of any length.
- A text is an `ImmutableArray<Character>` and keeps `+`; an array has no `+`.
- An operation that only reads takes the read-only type, so it accepts texts and arrays alike.
- A search stops at its first match.

### Consequences

- Good, because no operation on a read-only value sounds like a change.
- Good, because it reads like C# `new T[n]` with `Array.Fill`, and TypeScript `new Array(n).fill(value)`.
- Bad, because growing an array takes a built array and a copy loop, until a growable container exists (roadmap).
- Bad, because old scripts that call `resize` stop working (allowed by [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).

### Confirmation

`Array<Number>.filled(3, 0)` writes `[0, 0, 0]`; `[1].resize(2, 0)` writes "No overload for 'resize' matches arguments (Array<Number>, Number, Number)".

## More Information

- Supersedes [0037](0037-an-array-has-no-plus-and-texts-and-arrays-share-a-read-only-array.md).
- Confidence: Stated
- Evidence: owner decision in conversation (local)
