---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# Types are strict for good, and built-in constants cannot be overwritten

## Context and Problem Statement

[0005](0005-every-value-keeps-its-declared-type-and-built-in-constants-cannot-be-overwritten.md) recorded strict types without the reason behind them.

## Considered Options

1. Strict types, for good
2. Loose types

## Decision Outcome

Chosen option: "strict types, for good", because loose types let a value quietly become something else, a text that later turns into an array, as JavaScript shows. Quartz will never be loosely typed.

- Every value keeps its declared type.
- Built-in constants cannot be overwritten.

### Consequences

- Good, because a wrong value is reported at the line that makes it.
- Bad, because every conversion is written out.

### Confirmation

`x Number : "a";` is refused; `Number.pi()` cannot be assigned.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); supersedes [0005](0005-every-value-keeps-its-declared-type-and-built-in-constants-cannot-be-overwritten.md)
