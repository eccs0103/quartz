---
status: accepted
date: 2026-12-03
related: [0019, 0022]
---

# A text or a character knows nine escapes

## Context

A few letters after `\`, such as `\q`, stopped the script with no line and column, and others silently became a different character.

## Decision

- The nine are `\n` (new line), `\t` (tab), `\r` (carriage return), `\0` (character zero), `\\`, `\"`, `\'`, `\{` and `\}`.
- Any other `\` is refused at its line and column, `"a\qb"` for example.
