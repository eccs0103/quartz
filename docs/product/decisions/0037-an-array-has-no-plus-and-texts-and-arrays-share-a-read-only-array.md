---
status: superseded by 0040
date: 2026-12-10
decision-makers: project author
---

# An array has no `+`, and texts and arrays share a read-only array

## Context and Problem Statement

[0035](0035-texts-and-arrays-share-a-read-only-array.md) gave the read-only array a `+` that builds a new array. It looks as cheap as `1 + 2`, but it copies every element, and it was the only way to grow an array: a loop that adds 10 000 values one by one copied 50 005 000 elements. C# refuses `+` on arrays, and in TypeScript `[1] + [2]` turns into the text `"12"`.

## Considered Options

1. Keep `+` on arrays
2. Keep `+` and add an operation that adds in place
3. Remove `+` from arrays; a text keeps it

## Decision Outcome

Chosen option: "remove `+` from arrays; a text keeps it", because an operator must not hide a full copy. Everything else of [0035](0035-texts-and-arrays-share-a-read-only-array.md) stays:

- `ImmutableArray<Type>` can be read and searched: index, length, `contains`, `index_of`, `last_index_of`, `slice`, `resize`, `for … in`.
- `Array<Type>` is an `ImmutableArray<Type>` that can also change: set an element, `reverse`, `sort`, `fill`, `swap`.
- A text is an `ImmutableArray<Character>`, not an `Array<Character>`. A text keeps `+`: texts are short, and every language keeps it.
- An operation that only reads takes the read-only type, so it accepts texts and arrays alike: `String.join`, `item`, `sum`, `minimum`, `maximum`, `mean`.
- A search stops at its first match.

### Consequences

- Good, because no operator copies a whole array behind a cheap look.
- Good, because the language reads like C#, where arrays have no `+`.
- Bad, because an array grows only through `resize`, a named copy, until a growable container exists (roadmap).
- Bad, because old scripts that join arrays with `+` stop working (allowed by [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).

### Confirmation

`[1] + 2` writes "No overload for '[+]' matches arguments (Array<Number>, Number)"; `"a" + "b"` writes `ab`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
