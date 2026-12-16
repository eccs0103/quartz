---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# Quartz has no unions, and a nullable value may point nowhere

## Context and Problem Statement

[0017](0017-null-is-a-type-and-nullable-is-the-only-union.md) called `Type?` the only union. The author does not see it as a union at all, and wants no unions in the language.

## Considered Options

1. No unions; `Type?` is a value that may point to nothing
2. General unions such as `Number | String`

## Decision Outcome

Chosen option: "no unions", because a list such as `Number | Boolean | String | Array<String>` reads and works as a mess, while overloads say the same thing clearly.

- `Null` is a type that holds only `null`.
- `Type?` holds a `Type` or points nowhere (`null`).
- An operation that accepts several types is written as several overloads.

### Consequences

- Good, because every value has one type, and a reader never untangles a union.
- Bad, because an operation over several types is written once per type.

### Confirmation

`x Null : null;` runs and `x Null : 5;` is refused; `Number | String` is refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); supersedes [0017](0017-null-is-a-type-and-nullable-is-the-only-union.md)
