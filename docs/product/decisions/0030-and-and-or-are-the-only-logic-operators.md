---
status: superseded by 0033
date: 2026-12-03
decision-makers: project author
---

# And and or are the only logic operators

## Context and Problem Statement

[0029](0029-and-and-or-stop-early-and-a-type-takes-part-through-and-and-or-symbols.md) kept `&` and `|` as written operators beside `and` and `or`. Booleans then had two spellings that differed only in stopping early. This record takes over 0029.

## Considered Options

1. Keep `&` and `|` as written operators beside `and` and `or`
2. `and` and `or` are the only logic operators a script writes

## Decision Outcome

Chosen option: "`and` and `or` are the only logic operators", because one spelling per meaning is easier to learn and read.

1. A script writes `and` and `or`; `&` and `|` are not part of the language.
2. `and` and `or` always stop when the answer is known, and are never overloaded directly.
3. A type takes part in them through its operations `[&]` and `[|]`, as 0029 said: `left and right` gives `left` when `left` already decides the answer, else `left [&] right`. How a script's own type declares them comes with operator overloading.
4. `!`, `=`, `!=`, `<`, `>`, `<=` and `>=` stay symbols.

### Consequences

- Good, because there is one way to write each logic operator, and it is always safe as a guard.
- Bad, because scripts that use `&` or `|` stop working (allowed by [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).

### Confirmation

`false and fail()` never runs `fail`; `true & false` is refused with "Unexpected &".

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `grammar.ebnf` (`Disjunction`, `Conjunction`)
