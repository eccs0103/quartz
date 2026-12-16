---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# A name always comes before its type

## Context and Problem Statement

Data, parameters, loop variables and operations all pair a name with a type. The order must be one for all of them, and it must still work when an operation itself is held as data.

## Considered Options

1. `name Type` everywhere
2. `Type name`, as C# writes it

## Decision Outcome

Chosen option: "`name Type` everywhere", because it is the first use of the main rule ([0042](0042-quartz-keeps-the-smallest-structure-that-covers-the-whole-language.md)). An operation is `name() Type`, and a holder of such an operation reads `holder () Type`: the type still follows the name. With `Type name`, the type of a held operation would have to come before its name and the order would split.

### Consequences

- Good, because one order serves data, parameters, loop variables, results and held operations.
- Bad, because authors from C# or Java read the order reversed at first.

### Confirmation

`count Number : 0;`, `add(value Number) Number`, `for (index Number in …)` all put the type after the name.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `grammar.ebnf` (`Declaration`, `Parameter`, `Function`, `ForStatement`)
