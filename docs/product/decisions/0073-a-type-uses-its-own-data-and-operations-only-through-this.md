---
status: accepted
date: 2026-12-24
related: [0052, 0055, 0060, 0066, 0072]
---

# A type uses its own data and operations only through `this`

## Decision

- Inside a type, its data and operations are used only through `this`: `this._count`, `this.size()`. A bare `_count` or `size` is not found.
- In a static operation `this` is the type; in any other operation it is the value.
- So an operation never hides a type: with an operation named `Number`, the name `Number` still means the type.
