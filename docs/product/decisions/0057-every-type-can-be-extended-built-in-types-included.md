---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# Every type can be extended, built-in types included

## Context and Problem Statement

Script types are coming, and some will extend built-in ones: `Integer from Number`, `Index from Integer`. Sealing built-in types would make plain numbers faster, but would refuse such types forever.

## Considered Options

1. Built-in types are sealed
2. Every type is open, and every value is treated as possibly extended
3. Every type is open; a program pays only for the types it actually extends
4. A built-in type can be extended, but its operations cannot be replaced

## Decision Outcome

Chosen option: "every type is open; a program pays only for the types it actually extends", because no type may ever be refused as a base.

- Any type, `Number` and `String` included, can be extended, and its operations can be replaced.
- A program that extends no built-in type runs as fast as if they were sealed.
- A program that extends `Number` runs its number code slower, but correctly.

### Consequences

- Good, because nothing in the language is closed to scripts.
- Bad, because extending a built-in type slows that program's code for that type.

### Confirmation

`Integer from Number { … }` with a replaced `to_string()` runs, and a value of `Integer` held as a `Number` uses the replacement.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Compromise: the speed comes from assuming that a type has no children until the program declares one. This was chosen over treating every type as extended (3–4× slower on plain number code, measured). If the assumption ever misbehaves, Quartz returns to treating every type as extended; it never returns to refusing a base.
