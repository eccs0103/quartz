---
status: rejected
date: 2026-12-17
decision-makers: project author
---

# Named and optional arguments

## Context and Problem Statement

Long parameter lists and operations with a few optional inputs invite named arguments and default values.

## Considered Options

1. Named and optional arguments
2. Only positional arguments, with overloads for every shape

## Decision Outcome

Chosen option: "only positional arguments, with overloads", because every optional input can be written as one more overload, and a call is then never guessed at.

- Arguments are given in order, all of them.
- A parameter has no default value.
- A parameter never declares data by itself.

### Consequences

- Good, because which overload runs is always plain.
- Bad, because long lists stay long, and more overloads are written.

### Confirmation

`Console.write(value: 3)` and `fill(count Number : 0)` are refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Open: a template overload and a direct one overlapping, `f<T>(value T)` and `f(value Number)` called as `f(3)`.
