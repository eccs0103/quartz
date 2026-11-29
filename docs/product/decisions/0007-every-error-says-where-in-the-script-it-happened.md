---
status: accepted
date: 2024-08-03
decision-makers: project author
---

# Every error says where in the script it happened

## Context and Problem Statement

An error that names no place leaves the author searching.

## Considered Options

1. Every error names its line and column

## Decision Outcome

Chosen option: "every error names its position". Only this option is recorded.

### Consequences

- Good, because authors go straight to the line at fault.
- Bad, because none is recorded.

### Confirmation

Any failing script prints a message ending in `at line N column M`.

## More Information

- Confidence: Stated
- Evidence: CHANGELOG 0.1.15 ("any error now includes its position", 03.08.2024); 0.3.0 and 0.5.0 (better ranges and context)
