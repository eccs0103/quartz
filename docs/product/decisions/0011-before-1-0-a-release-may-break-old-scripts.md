---
status: accepted
date: 2026-03-07
decision-makers: project author
---

# Before 1.0, a release may break old scripts

## Context and Problem Statement

The language is still taking shape, and some changes cannot keep old scripts working.

## Considered Options

1. New releases may break compatibility; upgrading is at the user's own risk

## Decision Outcome

Chosen option: "releases may break compatibility", stated in the README while the project is under active development. Only this option is recorded.

### Consequences

- Good, because the language can still fix its design.
- Bad, because an upgrade can stop an old script from running.

### Confirmation

The README carries the compatibility warning.

## More Information

- Confidence: Stated
- Evidence: `README.md` line 5 (added 2026-03-07)
