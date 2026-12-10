---
status: superseded by 0037
date: 2026-12-10
decision-makers: project author
---

# Texts and arrays share a read-only array

## Context and Problem Statement

A text was an array of characters that refused every change when it ran: `"abc".sort()` was accepted as a call and failed only then. A text should be readable like an array, but a change to it should be refused like any operation it does not have.

## Considered Options

1. A text is an array of characters, and every changing operation fails on it
2. A read-only array, as in TypeScript: texts and arrays build on it, and only arrays can change

## Decision Outcome

Chosen option: "a read-only array", because what a value cannot do is then simply missing, not a trap that fails later.

- `ImmutableArray<Type>` can be read and searched: index, length, `contains`, `index_of`, `last_index_of`, `slice`, `resize`, `+`, `for … in`.
- `Array<Type>` is an `ImmutableArray<Type>` that can also change: set an element, `reverse`, `sort`, `fill`, `swap`.
- A text is an `ImmutableArray<Character>`, not an `Array<Character>`.
- An operation that only reads takes the read-only type, so it accepts texts and arrays alike: `String.join`, `Random.item`, `Math.sum`, `minimum`, `maximum`, `mean`.

### Consequences

- Good, because `"abc".sort()` is refused as "No overload", like any missing operation.
- Good, because a text still works wherever reading is enough.
- Bad, because `x Array<Character> : "ab";` is now refused, and old scripts that changed texts stop working (allowed by [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).
- Bad, because the read-only view is not enforced at the call: an array kept as `ImmutableArray<Number>` can still be sorted, because an operation is chosen by what the value is.

### Confirmation

`"abc".sort()` writes "No overload for 'sort' matches arguments (String)"; `String.join("-", "abc")` writes `a-b-c`; `x ImmutableArray<Number> : [1, 2];` holds.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); the roadmap item of 2026-12-10
