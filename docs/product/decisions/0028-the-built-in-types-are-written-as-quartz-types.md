---
status: superseded by 0054
date: 2026-12-03
---

# The built-in types are written as Quartz types

## Context

Some built-in operations were made many at once, by helpers and loops.

## Decision

- Every built-in operation is declared one by one, exactly as a script would declare it; only its body is written outside Quartz.
- `--header` lists them all, in the order they are declared.
