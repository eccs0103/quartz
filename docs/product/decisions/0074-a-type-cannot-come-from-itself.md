---
status: accepted
date: 2026-12-24
related: [0057]
---

# A type cannot come from itself

## Decision

- A type cannot come from itself, directly or through other types: `First() from First()` is refused at its line.
- Every other type can be a base ([0057](0057-every-type-can-be-extended-built-in-types-included.md)).
