---
status: accepted
date: 2026-12-04
decision-makers: project author
---

# `a != b` is `!(a = b)`, and equality cannot be overridden

## Context and Problem Statement

`!=` was an operation of its own on every value. It already gave the opposite of `=`, but a type could later override `!=` alone, and then `a != b` and `!(a = b)` would disagree. Quartz plans operator overloading, and `!` is one of the operators a type may override (see [0030](0030-and-and-or-are-the-only-logic-operators.md)).

## Considered Options

1. `!=` stays an operation of its own that a type may override
2. `a != b` always means `!(a = b)`, and `=` cannot be overridden

## Decision Outcome

Chosen option: "`a != b` always means `!(a = b)`", because two ways to ask the same question must never give different answers.

1. `a != b` runs `=` on the two values, then `!` on the result.
2. `=` cannot be overridden.
3. A type that overrides `!` is honoured by `!=` too.

### Consequences

- Good, because `a != b` and `!(a = b)` always agree.
- Good, because the built-in types list one operation fewer: `--header` no longer shows `[!=]`.
- Bad, because a type cannot give `!=` a meaning of its own.

### Confirmation

`1 != 2` writes `true`, `"a" != "a"` writes `false`, `nan != nan` writes `false`; `--header` has no `[!=]`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
