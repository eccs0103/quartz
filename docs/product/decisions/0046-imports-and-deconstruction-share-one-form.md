---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# Imports and deconstruction share one form

## Context and Problem Statement

A script takes names from a module, and later will take single operations from a type. Two forms for one idea would be two things to learn.

## Considered Options

1. One form: `from "system" use { Console }` and `from Console use { write }`
2. An `import` keyword ([0008](0008-the-import-keyword.md))

## Decision Outcome

Chosen option: "one form", because taking names from a module and taking names from a type are the same idea and are written the same way.

### Consequences

- Good, because one line shape covers both.
- Bad, because the form from a type waits until types in scripts exist (roadmap).

### Confirmation

`from "system" use { Console, Random };` runs today.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `grammar.ebnf` (`Import`); `.drafts/oop-bubble-sort.qrz`
