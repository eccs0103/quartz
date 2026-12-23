---
status: accepted
date: 2026-12-17
---

# Operations and data are written in snake case, types in Pascal case

## Context

camelCase hides every word after the first. `snake_case` and `PascalCase` read well at any length, and `_` counts as a word letter wherever text is searched by words.

## Decision

- Operations and data are `snake_case`: `to_string`, `square_root`.
- Types are `PascalCase`: `Number`, `MutableArray`.
- Prefixes such as `m_` are not used.
