---
status: accepted
date: 2026-12-10
decision-makers: project author
---

# A random is a value, and `Random.shared()` is the one everyone uses

## Context and Problem Statement

Every operation of `Random` was called on the type. A random source with a seed, which gives the same numbers every run, needs its own state, so it must be a value. C# works this way: `Random.Shared.Next()` or `new Random(42).Next()`.

## Considered Options

1. Keep `Random` as operations on the type
2. A `Random` is a value; one shared value is reached through the type

## Decision Outcome

Chosen option: "a `Random` is a value", because a seeded source then needs no second set of operations.

- `Random.shared()` gives the one shared `Random`. It is an operation until operations used like data exist.
- Every other operation is called on a `Random`: `Random.shared().integer(1, 6)`.
- A `Random` of your own, with a seed or without, comes with constructors (roadmap).
- Any type that later offers one value for everyone names it `shared`.
- `item` takes a read-only array only, so it takes texts too; the separate `item(text String)` is gone.

### Consequences

- Good, because the seeded `Random` adds constructors, not operations.
- Good, because one name, `shared`, means the same for every type.
- Bad, because calls are longer: `Random.shared().number()` instead of `Random.number()`.
- Bad, because old scripts that call `Random` stop working (allowed by [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).

### Confirmation

`Random.shared().integer(1, 1)` writes `1`; `Random.shared().item("a")` writes `a`; `Random.number()` is refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
