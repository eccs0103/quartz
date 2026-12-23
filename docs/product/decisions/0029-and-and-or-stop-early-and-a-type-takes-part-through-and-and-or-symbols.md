---
status: superseded by 0030
date: 2026-12-03
supersedes: [0018]
---

# And and or stop early, and a type takes part in them through & and |

## Context

Types may later overload operators, and an overloaded operator computes both sides before it runs.

## Decision

- `and` and `or` always stop when the answer is known, and are never overloaded directly.
- A type takes part by overloading `&` and `|`: `left and right` gives `left` when `left` already decides the answer, else `left & right`.
- `&` and `|` always run both sides.
- `!`, `=`, `!=`, `<`, `>`, `<=` and `>=` stay signs; there is no word `not`.
