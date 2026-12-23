---
status: accepted
date: 2023-11-29
supersedes: [0003]
related: [0049, 0063]
---

# Null exists only where the script writes or declares it

## Context

Before, any missing value silently counted as `null`.

## Decision

- A missing value is never taken as `null` by itself.
- Data whose type is not `Nullable<Type>` starts with a value: `x Number;` is refused.
- `x Nullable<Number>;` holds `null`.
