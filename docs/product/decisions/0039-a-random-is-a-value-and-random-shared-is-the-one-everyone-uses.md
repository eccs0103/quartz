---
status: accepted
date: 2026-12-10
related: [0038, 0069]
---

# A random is a value, and `Random.shared()` is the one everyone uses

## Context

Every operation of `Random` was called on the type, as if there were only one. C# works with values too: `Random.Shared`.

## Decision

- `Random.shared()` gives the one shared `Random`.
- Every other operation is called on a `Random`: `Random.shared().integer(1, 6)`; `Random.number()` is refused.
- Any type that offers one value for everyone names it `shared`.
- `item` takes a read-only array, so it takes a text too: `Random.shared().item("a")` gives `a`.
