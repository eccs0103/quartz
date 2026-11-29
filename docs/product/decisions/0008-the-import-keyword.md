---
status: deprecated
date: 2024-08-13
decision-makers: project author
---

# The import keyword

## Context and Problem Statement

Scripts wanted to run code from other files.

## Considered Options

1. An `import "path"` keyword
2. Paths passed when Quartz starts (still offered, see [0009](0009-run-quartz-interactively-from-files-or-from-the-web.md))

## Decision Outcome

Chosen option: "an `import` keyword". It is gone today; several scripts still run together when their paths are passed at start.

### Consequences

- Good, because one script could pull in another.
- Bad, because a script cannot include another file from inside itself.

### Confirmation

`import` is not a keyword today.

## More Information

- Confidence: Stated
- Evidence: CHANGELOG 0.1.16 (`import` keyword, 13.08.2024); absent from today's keyword list
