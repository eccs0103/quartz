---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# Quartz keeps the smallest structure that covers the whole language

## Context and Problem Statement

Every new feature can bring its own form and its own exceptions. The language's name stands for its main rule: one simple structure, repeated everywhere, like a crystal.

## Considered Options

Only this option is recorded.

## Decision Outcome

Chosen option: "the smallest structure that covers the whole surface", because a reader then learns one shape and meets it everywhere.

- Reading or running Quartz needs as few special cases as possible.
- Parts that do the same kind of job always look the same.
- When two designs compete, the one with fewer special cases wins, unless it breaks another rule in force.

### Consequences

- Good, because a script author learns a few shapes once and reads any script.
- Bad, because a convenient form that would add a special case waits, or never comes.

### Confirmation

Declarations, parameters, loop variables and results all read `name Type` ([0044](0044-a-name-always-comes-before-its-type.md)); imports and deconstruction share one form ([0046](0046-imports-and-deconstruction-share-one-form.md)).

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
