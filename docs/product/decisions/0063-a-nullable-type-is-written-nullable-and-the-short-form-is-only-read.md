---
status: accepted
date: 2026-12-19
decision-makers: project author
---

# A nullable type is written `Nullable<Type>`, and the short form is only read

## Context and Problem Statement

A nullable type had two spellings. Built-in operations and `--header` wrote `Number?`, while a script's own types and every error message wrote `Nullable<Number>`. Two spellings for one type teach two ways to say the same thing.

## Considered Options

1. Quartz writes only `Nullable<Type>`; `Type?` is still read
2. Quartz writes only `Type?`
3. Both spellings stay

## Decision Outcome

Chosen option: "Quartz writes only `Nullable<Type>`", so a reader meets one spelling everywhere.

- Everything Quartz shows (`--header`, error messages, built-in types, examples) writes `Nullable<Type>`.
- A script may still write `Type?`: Quartz reads it as `Nullable<Type>` and goes on, never refusing it and never suggesting it.

### Consequences

- Good, because one type has one name in every output.
- Bad, because the long form is longer to read in `--header` than `Number?`.

### Confirmation

`quartz --header` shows `index_of(value String) Nullable<Number>;`, and `x Number? : 5;` runs.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Supersedes the spelling `Type?` used in the wording of [0004](0004-null-exists-only-where-the-script-writes-or-declares-it.md), [0017](0017-null-is-a-type-and-nullable-is-the-only-union.md), [0020](0020-a-search-that-finds-nothing-gives-null.md) and [0049](0049-quartz-has-no-unions-and-a-nullable-value-may-point-nowhere.md); what those records decide still holds.
