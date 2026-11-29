---
status: superseded by 0004
date: 2023-11-28
decision-makers: project author
---

# A missing value counts as null everywhere

## Context and Problem Statement

Scripts could leave values out, and the language had to decide what that meant.

## Considered Options

1. Treat any missing value as `null`

## Decision Outcome

Chosen option: "treat any missing value as `null`", for a forgiving language. Only this option is recorded. Replaced one day later by [0004](0004-null-exists-only-where-the-script-writes-or-declares-it.md).

### Consequences

- Good, because scripts with gaps still ran.
- Bad, because mistakes turned silently into `null` instead of an error.

### Confirmation

Superseded; see 0004.

## More Information

- Confidence: Stated
- Evidence: CHANGELOG 0.1.7 (28.11.2023): "the absence of a value anywhere will be interpreted as null"
