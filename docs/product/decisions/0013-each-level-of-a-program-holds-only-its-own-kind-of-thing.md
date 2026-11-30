---
status: superseded by 0014
date: 2026-11-30
decision-makers: project author
---

# Each level of a program holds only its own kind of thing

## Context and Problem Statement

A language that lets anything appear anywhere makes programs hard to read: functions inside functions, loose code at the top of a file. Quartz sets one fixed nesting, so every author knows where each part belongs. This record takes over [0012](0012-functions-inside-functions.md), which declined only functions inside functions.

## Considered Options

1. Three fixed levels: a file holds only types; a type holds only operations and variables; an operation holds only running code and its local variables
2. Free nesting, where any part may appear at any level
3. Today's form, with functions and declarations at the top of a script

## Decision Outcome

Chosen option: "three fixed levels", because every part of a program then has exactly one place.

- **A file (module)** holds only type-level things: classes now, interfaces or other kinds of type if they come later.
- **A type** holds only operations and variables. Its operations are public for now; private operations come later. Its variables are private, as they are now.
- **An operation** holds only running code and its own variable declarations, as it does now. It never holds another operation or a type.

`.drafts/oop-bubble-sort.qrz` is the closest picture of this shape. It is a draft, not final.

### Consequences

- Good, because a reader always knows where to look: types at the top, behaviour inside types, steps inside operations.
- Good, because a program cannot grow hidden functions inside other functions.
- Bad, because a script can no longer be a few loose lines or loose functions. Even a small program needs a type around its `main`.
- Bad, because today's scripts with top-level functions must be rewritten when modules arrive (see [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).

### Confirmation

Once modules ship: a function, variable or statement placed directly in a file is refused; an operation or type inside an operation is refused; a type holds nothing but operations and variables. Until modules ship, today's release still accepts functions and declarations at the top of a script. Only the operation level is already in force: an operation body holds statements and nothing else.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `.drafts/oop-bubble-sort.qrz` (draft); `grammar.ebnf` (an operation body holds only statements)
