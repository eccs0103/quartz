---
status: superseded by 0068
date: 2026-12-17
supersedes: [0028]
---

# Built-in types are written in Quartz, and only what Quartz cannot express is native

## Context

The whole of the built-in modules was meant to be written in Quartz, with only what Quartz cannot express left outside.

## Decision

- A declaration with a body is written in Quartz, as a script would write it.
- A declaration that ends in `;` is native: arithmetic, text and array storage, the console and the like.
