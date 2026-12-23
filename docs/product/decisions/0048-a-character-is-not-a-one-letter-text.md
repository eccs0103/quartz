---
status: accepted
date: 2026-12-17
related: [0067]
---

# A character is not a one-letter text

## Context

A text is an array of characters, and a character is a character, just as a number is not an array that holds one number.

## Decision

- `'a'` is a `Character` and `"a"` is a `String`; `"ab"[0]` gives the character `'a'`.
