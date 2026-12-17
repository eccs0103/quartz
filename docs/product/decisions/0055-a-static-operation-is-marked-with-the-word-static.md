---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# A static operation is marked with the word `static`

## Context and Problem Statement

Types written in Quartz, built-in ones included, need operations that belong to the type rather than to a value: builders, `Iterator.range`, `String.join`.

## Considered Options

1. The word `static` in front of the operation
2. A mark from the environment or from the operation's shape

## Decision Outcome

Chosen option: "the word `static`", as written in the project's own sandbox script: `static main() Null { … }`.

### Consequences

- Good, because a type operation is visible at a glance, as in C# and TypeScript.
- Bad, because the language gains one keyword.

### Confirmation

`static range(maximum Number) Sequence<Number> { … }` is called as `Iterator.range(5)`; without `static` it is called on a value.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
