---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# A colon assigns and an equals sign compares

## Context and Problem Statement

Most languages use `=` to assign and `==` to compare, although everyone learns `=` as equality at school.

## Considered Options

1. `:` assigns, `=` compares
2. `=` assigns, `==` compares

## Decision Outcome

Chosen option: "`:` assigns, `=` compares", because `=` already means equality to everyone, and `:` already gives a word its value in JSON and in plain writing ("Example: this is how it works").

### Consequences

- Good, because `x = 3` means exactly what it means on paper.
- Bad, because authors coming from C-like languages must unlearn `=` for assignment.

### Confirmation

`x : 3;` stores 3; `x = 3` gives `true` or `false`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `grammar.ebnf` (`Assignment`, `Relation`)
