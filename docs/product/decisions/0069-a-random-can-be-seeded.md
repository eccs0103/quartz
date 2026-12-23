---
status: accepted
date: 2026-12-21
decision-makers: project author
---

# A `Random` can be seeded

## Context and Problem Statement

`Random.shared()` was the only generator, so a script could never repeat a run's numbers, for a test or a replay.

## Considered Options

1. Only the shared generator
2. A generator made from a seed, besides the shared one

## Decision Outcome

Chosen option: "A generator made from a seed".

- `Random.new(42)` gives the same numbers every run; two generators with one seed agree.
- `Random.shared()` takes its seed from the system's own randomness, never from the clock, so two programs started at once still differ.
- `random.range(from, to)` gives every number of the range once, in a shuffled order, without building them all first; not every order is possible.

### Consequences

- Good, because a run can be repeated.
- Bad, because `range` shuffles less thoroughly than shuffling an array.

### Confirmation

`Random.new(1).number() = Random.new(1).number()` writes `true`; `Random.shared().range(0, 5)` gives 0 to 4 once each.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Extends [0039](0039-a-random-is-a-value-and-random-shared-is-the-one-everyone-uses.md), which still holds.
