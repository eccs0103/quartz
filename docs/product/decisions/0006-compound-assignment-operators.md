---
status: deprecated
date: 2023-12-04
decision-makers: project author
---

# Compound assignment operators

## Context and Problem Statement

Short forms like `x +: 1` save typing.

## Considered Options

1. Offer `+:` `-:` `*:` `/:`
2. Only the full form `x : x + 1`

## Decision Outcome

Chosen option: "offer them". They ended in 0.1.12, removed as unstable and "temporarily"; they have not come back.

### Consequences

- Good, because scripts needed less typing while they lasted.
- Bad, because every update is written in full, `x : x + 1`.

### Confirmation

`x +: 1` is not valid today.

## More Information

- Confidence: Stated
- Evidence: CHANGELOG 0.1.10 (added `+:` `-:` `*:` `/:`, 04.12.2023); 0.1.12 ("temporarily removed unstable operators", 10.02.2024)
- 2026-12-17: the reason for the removal in 0.1.12 is not remembered (owner, in conversation, local)
