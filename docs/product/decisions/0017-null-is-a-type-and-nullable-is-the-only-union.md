---
status: superseded by 0049
date: 2026-11-30
---

# Null is a type and Nullable is the only union

## Decision

- `Null` is a type with its own operations; it holds one value, `null`.
- `Type?` is the union of `Type` and `Null`, and the only union in Quartz.
