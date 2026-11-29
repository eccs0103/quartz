---
status: accepted
date: 2023-11-29
decision-makers: project author
---

# Null exists only where the script writes or declares it

## Context and Problem Statement

A silent `null` hid mistakes, see [0003](0003-a-missing-value-counts-as-null-everywhere.md).

## Considered Options

1. `null` only when written, or allowed by a nullable type `Type?`
2. Any missing value is `null` (the earlier rule)

## Decision Outcome

Chosen option: "`null` only when written or declared", because a missing value must be the author's choice, never an accident. A variable whose type has no `?` must start with a value.

### Consequences

- Good, because a forgotten value is reported instead of running on as `null`.
- Bad, because authors must write `?` or `null` where they mean it.

### Confirmation

`x Number;` is refused; `x Number?;` holds `null`.

## More Information

- Confidence: Stated
- Evidence: CHANGELOG 0.1.9 ("the absence of a value is no longer automatically considered as null"); 0.5.0 (`Type?` nullable types); README example 2
