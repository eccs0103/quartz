---
status: accepted
date: 2026-12-17
related: [0014, 0042, 0075]
---

# Imports and deconstruction share one form

## Context

Taking names from a module and taking them out of a value or a type are the same idea.

## Decision

- Both are written `from … use { … }`: `from "environment" use { Console };` and `from X use { x, y, z }`.
- The form that takes names from a module runs today; the other one comes later.
