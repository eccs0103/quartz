---
status: deprecated
date: 2023-11-27
decision-makers: project author
---

# Output goes through a print keyword

## Context and Problem Statement

Early scripts needed a way to show results on screen.

## Considered Options

1. A `print` keyword
2. A function call, today `write(...)`

## Decision Outcome

Chosen option: "a `print` keyword". It ended in 0.1.15, when output became a regular function call.

### Consequences

- Good, because the first versions had one simple way to show output.
- Bad, because scripts written with `print` no longer run.

### Confirmation

`print` is not a keyword today; `write("text")` prints a line.

## More Information

- Confidence: Stated
- Evidence: CHANGELOG 0.1.5 (`print()` key block, 27.11.2023); 0.1.12 (`print` requires parentheses); 0.1.15 (a `Write(...Values)` function instead of the `print` keyword, 03.08.2024)
