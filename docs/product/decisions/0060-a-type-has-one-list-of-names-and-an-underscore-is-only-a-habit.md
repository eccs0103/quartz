---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# A type has one list of names, and an underscore is only a habit

## Context and Problem Statement

A type holds data and operations. They need names that never clash, and record 0052 writes data as `_count`.

## Considered Options

1. Any name; data and operations of a type share one list, a repeat is refused
2. Data must start with `_`
3. Data and operations may share a name

## Decision Outcome

Chosen option: "any name, one list per type", because it adds no rule.

- `_count` is a habit, not a rule.
- A type cannot hold data and an operation with the same name.

### Consequences

- Good, because the language gains no naming rule.
- Bad, because a getter needs a name other than its data's.
- Neutral: a required `_` may come later.

### Confirmation

`Counter(count Number) { count Number : count; count() Number return 1; }` is refused as declared twice.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
