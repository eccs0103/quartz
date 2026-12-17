---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# A value of a type is made only through the type's own builders

## Context and Problem Statement

A script's types need a way to make their values. It must look like an ordinary operation and still handle everything real constructors do: checks, derived data, several ways to build, logging, caching, and parents.

## Considered Options

1. A building operation run on an empty value (`[initialize]`)
2. No constructor; builders fill the data list directly
3. A public constructor on the type line
4. A private constructor on the type line; builders are the only way in

## Decision Outcome

Chosen option: "a private constructor on the type line", because every data line then has a value, and every job a constructor does sits in an ordinary operation's body.

- Every type is written `Counter(count Number) { … }`, with parentheses even when it takes nothing.
- Its data lines take their values from those parameters: `_count Number : count;`.
- That constructor is always private, with no mark. Outside the type, `Counter(3)` is refused as not accessible.
- Values reach the outside only through the type's static builders, which call `this(…)`: `static start(count Number) Counter return this(count);`.

### Consequences

- Good, because no value can be made from outside without passing the type's checks.
- Good, because a builder can check, compute, log, return a cached value or work with the finished value, all in a normal body.
- Good, because a type with only static operations cannot be built from outside.
- Bad, because each public way to build costs one builder line, even for a plain record.
- Bad, because builder names need a convention.

### Confirmation

`Counter.start(3)` gives a Counter; `Counter(3)` outside the type is refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); type study round 11 (local)
- Open: how a child calls its parent's private constructor (`BigCounter(size Number) from Counter(size * 10)`); whether builders get a mark.
