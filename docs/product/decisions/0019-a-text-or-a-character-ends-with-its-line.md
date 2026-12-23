---
status: accepted
date: 2026-11-30
related: [0022, 0023]
---

# A text or a character ends with its line

## Context

A text could run over several lines, so one forgotten quote swallowed the code below it, up to the next quote.

## Decision

- A line break between the two quotes is refused, at the line and column of the first quote.
- A new line inside a text is written `\n`: `"one\ntwo"` gives two lines.
