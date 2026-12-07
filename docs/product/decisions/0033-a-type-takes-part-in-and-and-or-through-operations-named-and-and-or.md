---
status: accepted
date: 2026-12-07
decision-makers: project author
supersedes: 0030
---

# A type takes part in and and or through operations named and and or

## Context and Problem Statement

[0030](0030-and-and-or-are-the-only-logic-operators.md) removed `&` and `|` from scripts, but a type still took part in `and` and `or` through operations named `[&]` and `[|]`. The built-in types then listed two signs that no script may write.

## Considered Options

1. Keep the operations named `[&]` and `[|]`
2. Name the operations after the words: `[and]` and `[or]`

## Decision Outcome

Chosen option: "Name the operations after the words", because the built-in types should list only what a script writes.

1. A script writes `and` and `or`; `&` and `|` are no part of the language at all, not even as names of operations.
2. `and` and `or` always stop when the answer is known and are never overloaded directly.
3. A type takes part through its operations `[and]` and `[or]`: `left and right` gives `left` when `left` already decides the answer, else `left [and] right`.

### Consequences

- Good, because the built-in types, the script and the editor all use the same two words.
- Bad, because an operation name in brackets is now a word for the first time.

### Confirmation

`--header` lists `[and](other Boolean) Boolean` and `[or](other Boolean) Boolean` under `Boolean`; `true & false` is refused with "Unexpected character '&'".

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
