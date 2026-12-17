---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# The header writes types as scripts do

## Context and Problem Statement

`--header` shows built-in types without the type line's parentheses ([0052](0052-a-value-of-a-type-is-made-only-through-the-types-own-builders.md)) and without the word `static` ([0055](0055-a-static-operation-is-marked-with-the-word-static.md)), so static operations look like operations on a value.

## Considered Options

1. The header writes `static` and `()` on every type line
2. The header stays as it is until built-in types are read from Quartz files

## Decision Outcome

Chosen option: "`static` and `()` everywhere", so the header reads as Quartz a script could hold.

- Every type line has its parentheses, `Any()` included.
- Every static operation starts with `static`.

### Consequences

- Good, because a reader tells type operations from value operations.
- Bad, because `()` on a built-in type tells nothing: its constructor is never reachable. It is kept for one shape; a meaning may come with abstract types.

### Confirmation

`quartz --header` shows the type line `Iterator()` and the line `static range(maximum Number) Sequence<Number>;`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
