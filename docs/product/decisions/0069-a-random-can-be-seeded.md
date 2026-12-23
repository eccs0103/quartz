---
status: accepted
date: 2026-12-21
related: [0039]
---

# A `Random` can be seeded

## Decision

- `Random.new(42)` gives the same numbers every run; two generators with one seed agree.
- `Random.shared()` takes its seed from the system's own randomness, never from the clock.
- `random.range(from, to)` gives every number of the range once, in a shuffled order; not every order is possible.
