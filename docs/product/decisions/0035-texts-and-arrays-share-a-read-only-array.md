---
status: superseded by 0037
date: 2026-12-10
---

# Texts and arrays share a read-only array

## Context

A text was an array of characters that refused every change only when it ran: `"abc".sort()` was accepted as a call and failed then.

## Decision

- `ImmutableArray<Type>` can be read and searched, as in TypeScript.
- `Array<Type>` is an `ImmutableArray<Type>` that can also change.
- A text is an `ImmutableArray<Character>`, so `"abc".sort()` is refused like any missing operation.
- An operation that only reads takes the read-only type, so it accepts texts and arrays alike.
