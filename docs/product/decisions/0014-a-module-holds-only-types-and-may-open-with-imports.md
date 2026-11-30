---
status: accepted
date: 2026-11-30
decision-makers: project author
---

# A module holds only types and may open with imports

## Context and Problem Statement

A module holds only types ([0013](0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md)), but it must name the types it uses from other modules, and that line is not a type. The levels of a program also need one fixed set of names: module, type, operation, data.

## Considered Options

1. Three fixed levels, with import lines allowed at the top of a module
2. Three fixed levels with no exception ([0013](0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md))
3. Every name always present, with nothing to import

## Decision Outcome

Chosen option: "three fixed levels, with import lines allowed at the top of a module", because a script then uses only the types it names, and every other part of a program still has exactly one place.

- **A module** (a file) opens with any number of import lines, then holds only types. Other kinds of type, such as interfaces, may come later.
- **A type** holds only operations and data. Its operations are public for now; private operations come later. Its data are always private.
- **An operation** holds only running code and its own data. It never holds another operation or a type.

What each word covers, and its aliases, are in the [glossary](../GLOSSARY.md). `.drafts/oop-bubble-sort.qrz` is the closest picture of this shape. It is a draft, not final.

### Consequences

- Good, because a reader sees at the top of a module what it uses.
- Good, because a reader always knows where to look: types in the module, behaviour inside types, steps inside operations.
- Good, because a program cannot grow hidden operations inside other operations.
- Bad, because even a small script needs an import line to print, and a type around its `main`.
- Bad, because scripts that use today's built-in names or top-level operations must be rewritten (see [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).

### Confirmation

Once imports ship: an import line after the first type is refused, and a name that was not imported is not found. Once modules ship: an operation, data or a statement placed directly in a module is refused; an operation or type inside an operation is refused; a type holds nothing but operations and data. Until modules ship, today's release still accepts operations and data at the top of a script. Only the operation level is already in force: an operation body holds statements and nothing else.

## More Information

- Confidence: Stated
- Wording corrected in place on 2026-11-30 at the owner's request; the decision is unchanged
- Evidence: owner decision in conversation (local); `.drafts/oop-bubble-sort.qrz` (draft); `grammar.ebnf` (an operation body holds only statements)
