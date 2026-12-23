---
status: accepted
date: 2026-12-24
related: [0014, 0042, 0057, 0059, 0060, 0065, 0073]
---

# Every part of a program is a layer, and all layers work alike

## Decision

- Every part of a program is a layer, and all layers work alike: a layer holds named things and nothing else.
- Each layer can declare exactly what it can have ([0014](0014-a-module-holds-only-types-and-may-open-with-imports.md)): a module its types, a type its operations and data, an operation its data.
- A name that a layer does not hold is looked for in the next layer. `this.size()` runs the `size` of the value's own type, else the one of the type it comes from. A bare name in an operation is its own data, else a name of its module.
- No kind of part gets a way of its own to keep or find its names.
