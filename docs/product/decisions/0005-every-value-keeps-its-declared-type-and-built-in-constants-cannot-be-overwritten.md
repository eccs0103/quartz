---
status: superseded by 0051
date: 2023-11-29
decision-makers: project author
---

# Every value keeps its declared type, and built-in constants cannot be overwritten

## Context and Problem Statement

Authors need to trust that a variable holds what its type says.

## Considered Options

1. Strict types, checked while the script runs, and read-only built-in constants

## Decision Outcome

Chosen option: "strict types and read-only constants", because the changelog makes typing strict and protects `pi` and `e` from change. Only this option is recorded.

### Consequences

- Good, because a wrong type is caught at the line that causes it.
- Bad, because values must be converted on purpose, for example with `to_string()`.

### Confirmation

Assigning a `String` to a `Number` variable, or writing to `pi`, is an error.

## More Information

- Confidence: Stated
- Evidence: CHANGELOG 0.1.9 (`E` and `Pi` are non-writable); 0.3.0 (strict typing, 24.09.2025); 0.7.0 (stricter argument checks)
