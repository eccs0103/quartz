---
status: accepted
date: 2026-12-17
related: [0033]
---

# And and or are words, and not is a sign

## Context

`and` and `or` are the only operators that stop early, and the words mark them as special. A word `not` would pull `!=` into words too, then every comparison, and `3 >= 6.minimum(n)` would become a sentence.

## Decision

- `and` and `or` are words; `!`, `!=` and the comparisons are signs.
- `&&`, `||` and `not` are refused.
