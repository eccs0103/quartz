---
status: accepted
date: 2026-12-07
supersedes: [0030]
related: [0031, 0047]
---

# A type takes part in and and or through operations named and and or

## Context

`&` and `|` were already gone from scripts, but the built-in types still listed operations named `[&]` and `[|]`.

## Decision

- `and` and `or` are the only logic operators that join two values; `&` and `|` are no part of the language, not even as names of operations.
- They always stop when the answer is known, `false and fail()` never runs `fail`, and are never overloaded directly.
- A type takes part through its operations `[and]` and `[or]`: `left and right` gives `left` when `left` already decides the answer, else `left [and] right`.
