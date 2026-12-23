---
status: accepted
date: 2026-12-03
related: [0019, 0023]
---

# A text takes data in braces

## Context

Data was put into a text with a chain of `+` and `to_string()`. The alternative refused is a second kind of text with a mark in front, such as `t"…"`.

## Decision

- Every text takes data of any type in braces: `"Hello {name}, you are {age}"`, `"{age + 1}"`.
- There is one kind of text, with no mark in front.
- A real `{` is written `\{`: `"\{name}"` gives `{name}`.
- Empty braces add nothing: `"[{}]"` gives `[]`.
- A `{` without its `}` is refused with its line and column.
