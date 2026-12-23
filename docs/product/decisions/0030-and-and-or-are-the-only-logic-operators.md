---
status: superseded by 0033
date: 2026-12-03
supersedes: [0029]
---

# And and or are the only logic operators

## Context

Booleans had two spellings, `and` and `&`, that differed only in stopping early.

## Decision

- A script writes `and` and `or`; `&` and `|` are not operators a script can write.
- `and` and `or` always stop when the answer is known, and are never overloaded directly.
- A type takes part through its operations `[&]` and `[|]`.
- `!`, `=`, `!=`, `<`, `>`, `<=` and `>=` stay signs.
