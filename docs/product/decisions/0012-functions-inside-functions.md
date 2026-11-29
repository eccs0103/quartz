---
status: superseded by 0013
date: 2026-11-30
decision-makers: project author
---

# Functions inside functions

## Context and Problem Statement

A function could be declared inside another function's body.

## Considered Options

1. Allow functions inside functions
2. Declare functions only at the top level of a script

## Decision Outcome

Declined: "allow functions inside functions". Functions are declared only at the top level of a script.

### Consequences

- Good, because every function is visible in one place, at the top level of a script.
- Bad, because a helper function cannot be hidden inside the one function that uses it.

### Confirmation

A function declaration inside a function body is refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `grammar.ebnf` (`Function` appears only under `Program`)
