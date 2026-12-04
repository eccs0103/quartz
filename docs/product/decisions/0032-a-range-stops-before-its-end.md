---
status: accepted
date: 2026-12-05
decision-makers: project author
---

# A range stops before its end

## Context and Problem Statement

`Iterator.range(from, to, step)` counts from `from` toward `to`. It was unclear whether `to` belongs to the range, and a fractional step drifted: `Iterator.range(0, 1, 0.1)` gave 11 values, the last one `0.9999999999999999`. Python, Go and NumPy stop before the end; Julia and MATLAB reach it; Rust, Kotlin and Ruby offer both forms.

## Considered Options

1. The end is included, `[from, to]`
2. The end is excluded, `[from, to)`

## Decision Outcome

Chosen option: "The end is excluded, `[from, to)`", because it is what most languages do for a function named `range`, and it is what Quartz already did.

1. `Iterator.range(0, 10)` gives 0 … 9, ten values.
2. The same holds for any step, whole or fractional, rising or falling.
3. Every value is exact for its place: a fractional step never drifts. `Iterator.range(0, 1, 0.1)` gives ten values, 0 … 0.9.

### Consequences

- Good, because `Iterator.range(0, n)` gives exactly `n` values.
- Good, because a fractional step gives the same count a reader expects, never one more from rounding.
- Bad, because reaching the end needs a `to` one step past it: `Iterator.range(0, 1.1, 0.1)` for 0 … 1.

### Confirmation

`Iterator.range(0, 10)` writes 0 … 9; `Iterator.range(0, 1, 0.1)` writes ten values ending in `0.9`; `Iterator.range(1, 0, -0.25)` writes 1, 0.75, 0.5, 0.25.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); README `Iterator.range(1, 11)` gives 1 … 10; the official docs of Python, Go, NumPy, Rust, Kotlin, Ruby, Julia, MATLAB and .NET
