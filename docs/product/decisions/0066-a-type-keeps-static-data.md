---
status: accepted
date: 2026-12-21
related: [0052, 0055, 0073]
---

# A type keeps static data

## Decision

- Data marked `static` exists once per type: `static _made Number : 0;`.
- It is set once, in the order written, when its module is read; a value that needs a type declared further down is not ready yet.
- It is private to the type, like other data, and its operations reach it through `this`: `this._made`.
- Static data without a value must be `Nullable<Type>`.
