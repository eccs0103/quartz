---
status: accepted
date: 2026-12-17
related: [0059, 0072, 0074]
---

# Every type can be extended, built-in types included

## Context

No type may ever be refused as a base. Speed comes from assuming that a type has no children until the program declares one, chosen over treating every type as extended, which ran plain number code 3 to 4 times slower. If that assumption ever misbehaves, Quartz treats every type as extended again and still refuses no base.

## Decision

- Any type, `Number` and `String` included, can be extended, and its operations can be replaced.
- A program pays only for what it extends: one that extends `Number` runs its number code slower, but correctly.
- A child held as its parent still uses its own operations: an `Integer` held as a `Number` uses the `to_string()` of `Integer`.
