---
status: accepted
date: 2026-12-21
related: [0007]
---

# A refused call names the type and operation

## Context

The message listed the value a call was made on among its arguments: `No overload for 'clamp' matches arguments (Number, String, Number)`.

## Decision

- The message names the type and the operation, and lists only the arguments: `No overload for 'Number.clamp' matches arguments (String, Number)`.
