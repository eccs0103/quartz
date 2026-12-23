---
status: accepted
date: 2026-12-17
related: [0014, 0072, 0073]
---

# A type has one list of names, and an underscore is only a habit

## Decision

- Data and operations of a type share one list of names; a repeat is refused: a type cannot hold both `count` as data and `count()`.
- Any name is allowed. The `_` in `_count` is a habit, not a rule.
