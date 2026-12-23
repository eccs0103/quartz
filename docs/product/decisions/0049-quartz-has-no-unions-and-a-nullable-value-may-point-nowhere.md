---
status: accepted
date: 2026-12-17
supersedes: [0017]
related: [0004, 0020, 0053, 0063]
---

# Quartz has no unions, and a nullable value may point nowhere

## Context

A list such as `Number | Boolean | String | Array<String>` reads as a mess and works as a mess; overloads say the same thing. A nullable value is not a union but a pointer that may point nowhere.

## Decision

- There are no unions: `Number | String` is refused. An operation that accepts several types is written as several overloads.
- `Null` is a type with its own operations; it holds only `null`: `x Null : 5;` is refused.
- `Nullable<Type>` holds a `Type` or points nowhere (`null`).
