---
status: accepted
date: 2026-12-17
related: [0041, 0052, 0055]
---

# The header writes types as scripts do

## Context

`--header` showed built-in types without parentheses and without `static`, so static operations looked like operations on a value.

## Decision

- Every type line has its parentheses, `Any()` included.
- Every static operation starts with `static`: `static range(maximum Number) Sequence<Number>;`.
