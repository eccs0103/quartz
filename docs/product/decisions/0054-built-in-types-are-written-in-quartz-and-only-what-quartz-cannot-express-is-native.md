---
status: superseded by 0068
date: 2026-12-17
decision-makers: project author
---

# Built-in types are written in Quartz, and only what Quartz cannot express is native

## Context and Problem Statement

Record 0028 declared every built-in operation one by one, but kept every body outside Quartz. Most bodies, such as `wrap`, `contains` or `trim`, can be written in Quartz itself.

## Considered Options

1. Every body stays outside Quartz (0028)
2. Bodies are written in Quartz; a declaration that ends in `;` has a native body

## Decision Outcome

Chosen option: "bodies are written in Quartz", because the built-in types then read as ordinary Quartz code, and only the parts Quartz cannot express stay native.

- A declaration with a body is written in Quartz, as a script would write it.
- A declaration that ends in `;` is native: arithmetic, math functions, number text, character codes, text and array storage, console and the random generator.
- A body that would only rename a native call stays native.

### Consequences

- Good, because the built-in modules show how they work, line by line, in the language itself.
- Good, because an operation moves into Quartz without changing what it does or how it fails.
- Bad, because a built-in body in Quartz is only as fast as Quartz.

### Confirmation

The `global` and `system` modules are Quartz text; each operation without a body is one of the native kinds above.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Supersedes [0028](0028-the-built-in-types-are-written-as-quartz-types.md)
