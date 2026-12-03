---
status: accepted
date: 2026-12-03
decision-makers: project author
---

# Nan and infinity are words of the language, and nan equals nan

## Context and Problem Statement

A script reached "not a number" and infinity through `Number.nan()` and `Number.infinity()`, and checked for it with `is_nan()`, because in JavaScript `NaN === NaN` is false.

## Considered Options

1. Keep them as operations of `Number`, with `nan` never equal to itself
2. `nan` and `infinity` are words of the language like `null`, `true` and `false`, and `nan = nan` is `true`

## Decision Outcome

Chosen option: "`nan` and `infinity` are words of the language, and `nan = nan` is `true`", because a value written in the script should compare like any other value. `-infinity` is written with a minus.

### Consequences

- Good, because `value = nan` is the check, and no extra operation is needed.
- Good, because the words can never be overwritten (see [0005](0005-every-value-keeps-its-declared-type-and-built-in-constants-cannot-be-overwritten.md)).
- Bad, because `nan` and `infinity` can no longer be used as names.

### Confirmation

`nan = nan` writes `true`; `0 / 0 = nan` writes `true`; `1 / 0 = infinity` writes `true`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `grammar.ebnf` (`Atomic`, `Keyword`)
