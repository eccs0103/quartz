---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# A script fails on purpose by throwing an Error

## Context and Problem Statement

Built-in operations refuse wrong values (`5.clamp(3, 1)`), and once their bodies are written in Quartz, Quartz itself must be able to refuse. Scripts need the same.

## Considered Options

1. `throw`, taking only an `Error` or a type that extends it
2. Throwing any value

## Decision Outcome

Chosen option: "`throw` takes only an `Error`", so every failure carries a message and can later be told apart by its type.

- `throw` ends the program with the error's message and the place it happened (rule 5).
- Anything other than an `Error` or its children is refused where it is thrown.
- There is no way to catch an error yet.
- The keyword's name may still change.

### Consequences

- Good, because scripts and built-ins refuse wrong values the same way.
- Bad, because a thrown error cannot be handled yet; it always ends the program.

### Confirmation

Throwing an `Error` stops the program with its message; `throw 5;` is refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Open: how a script builds its `Error`, and which line an error thrown inside a built-in names.
