---
status: accepted
date: 2026-12-07
decision-makers: project author
---

# `a <= b` is `(a < b) or (a = b)`

## Context and Problem Statement

`<=` and `>=` were operations of their own on numbers, characters and texts. Once a type may override `<` or `>`, an own `<=` could disagree with them, the same problem [0031](0031-a-not-equal-b-is-not-a-equal-b-and-equality-cannot-be-overridden.md) solved for `!=`.

## Considered Options

1. `<=` and `>=` stay operations of their own
2. `a <= b` always means `(a < b) or (a = b)`, and `a >= b` means `(a > b) or (a = b)`

## Decision Outcome

Chosen option: "`a <= b` always means `(a < b) or (a = b)`", because two ways to ask the same question must never give different answers.

1. `a <= b` runs `<`; only when that is not already `true` does it run `=`, and joins the two with `or`. `>=` does the same with `>`.
2. `a <= b` is allowed exactly when `a < b` is; a refusal names `<`, the operation a type can declare.
3. A type that overrides `<` or `>` is honoured by `<=` and `>=` too.

### Consequences

- Good, because `a <= b` and `(a < b) or (a = b)` always agree.
- Good, because the built-in types list two operations fewer each: `--header` no longer shows `[<=]` and `[>=]`.
- Bad, because a type cannot give `<=` a meaning of its own.

### Confirmation

`1 <= 2`, `2 <= 2` and `nan <= nan` write `true`; `3 <= 2` writes `false`; `3 <= true` is refused with "No overload for '[<]'"; `--header` has no `[<=]` or `[>=]`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
