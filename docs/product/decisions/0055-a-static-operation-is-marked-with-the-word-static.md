---
status: accepted
date: 2026-12-17
related: [0052, 0061, 0062, 0066, 0073]
---

# A static operation is marked with the word `static`

## Decision

- An operation that belongs to the type is marked `static`: `static range(maximum Number) Sequence<Number> { … }` is called as `Iterator.range(5)`.
- Without `static` it is called on a value.
