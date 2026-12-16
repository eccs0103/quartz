---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# Operations and data are written in snake case, types in Pascal case

## Context and Problem Statement

Names joined from several words need one way of writing. camelCase hides every word after the first.

## Considered Options

1. `snake_case` for operations and data, `PascalCase` for types
2. `camelCase` for operations and data

## Decision Outcome

Chosen option: "`snake_case` and `PascalCase`", because both read well at any length, and `_` already counts as a word letter wherever text is searched by words. Prefixes such as `m_` are not used.

### Consequences

- Good, because `to_string` and `square_root` read as their words.
- Bad, because authors from C# or JavaScript change habits.

### Confirmation

Built-in operations read `to_string`, `index_of`, `square_root`; types read `Number`, `ImmutableArray`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `global.header.qrz`
