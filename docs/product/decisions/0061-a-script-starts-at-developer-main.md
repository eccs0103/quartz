---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# A script starts at `Developer.main()`

## Context and Problem Statement

A module holds only types ([0014](0014-a-module-holds-only-types-and-may-open-with-imports.md)), so the place a script starts must sit inside a type.

## Considered Options

1. A fixed type and operation: `Developer.main()`
2. Any type that holds one static `main()`
3. A fixed type named `Program`

## Decision Outcome

Chosen option: "`Developer.main()`", as the project's own scripts already write it.

- A script runs the static operation `main()` of its type `Developer`.
- A script without it is refused before it runs.

### Consequences

- Good, because the start of every script is found at one known name.
- Bad, because even a small script needs the type `Developer`.

### Confirmation

`Developer() { static main() Null { … } }` runs; the same `main()` in another type does not.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `sandbox.qrz`
