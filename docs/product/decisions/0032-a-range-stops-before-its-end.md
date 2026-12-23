---
status: accepted
date: 2026-12-05
---

# A range stops before its end

## Context

It was unclear whether `to` belongs to the range, and `Iterator.range(0, 1, 0.1)` gave 11 values, the last one `0.9999999999999999`. Python, Go and NumPy stop before the end too.

## Decision

- `Iterator.range(from, to, step)` is `[from, to)`: `Iterator.range(0, 10)` gives 0 … 9.
- The same holds for any step, whole or fractional, rising or falling: `Iterator.range(1, 0, -0.25)` gives 1, 0.75, 0.5, 0.25.
- A fractional step never drifts: `Iterator.range(0, 1, 0.1)` gives ten values, 0 … 0.9.
