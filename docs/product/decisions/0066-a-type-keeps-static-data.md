---
status: accepted
date: 2026-12-21
decision-makers: project author
---

# A type keeps static data

## Context and Problem Statement

A type could hold data only per value. Something that exists once per type, such as the one shared `Random` or a count of values made, had nowhere to live.

## Considered Options

1. No static data
2. Data marked `static` on a type, one value per type

## Decision Outcome

Chosen option: "Data marked `static` on a type", written like other data: `static _shared Random : this(Entropy.seed());`.

- It is set once, in the order written, when its module is read.
- Static operations of the type reach it through `this`, `this._shared`; like other data it is private to the type.
- Static data without a value must be `Nullable<Type>`.

### Consequences

- Good, because one shared value per type is written in Quartz, not built into the language.
- Bad, because a static value that names a type declared further down the module is not ready yet.

### Confirmation

A type with `static _made Number : 0;` counts the values its builder makes; `Box._size` outside `Box` is refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
