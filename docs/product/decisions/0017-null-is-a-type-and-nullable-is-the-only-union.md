---
status: superseded by 0049
date: 2026-11-30
decision-makers: project author
---

# Null is a type and Nullable is the only union

## Context and Problem Statement

Authors need to know what they may do with a value that can be `null`. [0004](0004-null-exists-only-where-the-script-writes-or-declares-it.md) says where `null` may appear; this record says what it is.

## Considered Options

Only this option is recorded.

## Decision Outcome

Chosen option: "`Null` is a type like any other, and `Nullable` is a union".

- **`Null`** is a type with its own operations. It holds one value: `null`.
- **`Type?`**, also written `Nullable<Type>`, is the union of `Type` and `Null`: its value is one or the other.
- It is the **only** union in Quartz.

### Consequences

- Good, because `null` follows the same rules as every other value: `null` can be compared and turned into text.
- Good, because a reader meets one kind of union and no others.
- Bad, because data cannot be declared as one of two other types; only `Any` is wider.

### Confirmation

`x Null : null;` runs and `x Null : 5;` is refused. On a `String?` that holds `null`, `to_string()` gives `null`, because `Null` has it, and `length()` is refused, because only `String` has it.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `global.header.qrz` (`Null from Any`)
