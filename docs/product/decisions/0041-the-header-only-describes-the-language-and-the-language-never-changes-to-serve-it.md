---
status: accepted
date: 2026-12-11
decision-makers: project author
---

# The header only describes the language, and the language never changes to serve it

## Context and Problem Statement

`quartz --header` writes the built-in types and their operations as Quartz header files ([0027](0027-quartz-is-called-like-an-operation-with-three-overloads.md), [0028](0028-the-built-in-types-are-written-as-quartz-types.md)). A refactor proposed new reading points in the language core only so that the header could be written without looking inside it. That raised the question of which one serves the other.

## Considered Options

1. The header is a description laid on top of the language; the language never changes for it
2. The language may grow parts whose only use is the header

## Decision Outcome

Chosen option: "the header is a description laid on top of the language", because what a script can do must be decided by the language alone:

- The header reads the language as it is.
- Nothing in the language exists, changes its shape or carries extra data only so the header can be written.
- A change made for the header is accepted only when it is also a normal change for the language itself.

### Consequences

- Good, because the language never bends to its own description.
- Good, because the header can be rewritten or replaced without touching what scripts do.
- Bad, because the header may have to work harder to read the language than a header-only shortcut would.

### Confirmation

Every change that touches the header also passes on its own merit for the language, and every script runs the same with or without it.

## More Information

- Related: [0027](0027-quartz-is-called-like-an-operation-with-three-overloads.md), [0028](0028-the-built-in-types-are-written-as-quartz-types.md)
- Confidence: Stated
- Evidence: owner decision in conversation (local); the header writer reads the interpreter's types and their operations. When the decision was made, two interpreter members were read only by the header (the module list and a module's type list); they are open refactor items
