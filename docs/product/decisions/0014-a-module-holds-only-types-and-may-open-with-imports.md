---
status: accepted
date: 2026-11-30
supersedes: [0013]
related: [0046, 0060, 0061, 0072]
---

# A module holds only types and may open with imports

## Decision

- **A module** (a file) opens with any number of import lines, then holds only types.
- **A type** holds only operations and data. Its operations are public for now; its data are always private.
- **An operation** holds only running code and its own data. It never holds another operation or a type.
- Anything in another place is refused, for example an operation or data placed directly in a module.

What each word covers is in the [glossary](../GLOSSARY.md).
