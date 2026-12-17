---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# A child type gives its parent its values on the type line

## Context and Problem Statement

A type's constructor is private ([0052](0052-a-value-of-a-type-is-made-only-through-the-types-own-builders.md)), so a child type needs a way to fill its parent's data. 0052 left this open.

## Considered Options

1. The parent's values on the child's type line
2. A finished parent value passed into the child's `this(…)`
3. Only parents built with `()` for now

## Decision Outcome

Chosen option: "the parent's values on the child's type line", because it is the shape 0052 already showed, and it adds one rule only.

- A child names its parent with the parent's values: `BigCounter(size Number) from Counter(size * 10) { … }`.
- The parent's private constructor reaches its children.

### Consequences

- Good, because a child is written in one line, with no extra builder in the parent.
- Bad, because "private" now covers children too.

### Confirmation

`BigCounter.start(2)` gives a value whose `Counter` data were filled from `2 * 10`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
