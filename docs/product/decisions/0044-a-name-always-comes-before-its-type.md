---
status: accepted
date: 2026-12-17
related: [0042]
---

# A name always comes before its type

## Context

This is the first use of the main rule ([0042](0042-quartz-keeps-the-smallest-structure-that-covers-the-whole-language.md)). An operation is `name() Type`, and data that holds one reads `holder () Type`: the type still follows the name. With `Type name`, the type of a held operation would come before its name and the order would split.

## Decision

- Data, parameters, loop variables and operations all put the name first: `count Number : 0;`, `add(value Number) Number`, `for (index Number in …)`.
