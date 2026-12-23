---
status: accepted
date: 2026-12-19
related: [0004, 0020, 0049]
---

# A nullable type is written `Nullable<Type>`, and the short form is only read

## Context

A nullable type had two spellings: some output wrote `Number?`, some `Nullable<Number>`.

## Decision

- Everything Quartz shows (`--header`, error messages, built-in types, examples) writes `Nullable<Type>`.
- A script may still write `Type?`: Quartz reads it as `Nullable<Type>` and goes on, never refusing it and never suggesting it.
