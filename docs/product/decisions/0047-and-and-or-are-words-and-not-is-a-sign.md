---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# And and or are words, and not is a sign

## Context and Problem Statement

`and` and `or` are words while `!` is a sign. Both are logic, so the split needs a reason.

## Considered Options

1. `and`, `or` as words; `!` as a sign
2. Every logic operator as a word, `not` included

## Decision Outcome

Chosen option: "`and` and `or` as words, `!` as a sign", because `and` and `or` are the only operators that stop early ([0033](0033-a-type-takes-part-in-and-and-or-through-operations-named-and-and-or.md)), and the words mark them as special. A word `not` would pull `!=` into words, then every comparison, and `3 >= 6.minimum(n)` would become a sentence.

### Consequences

- Good, because the operators that may skip their right side stand out.
- Bad, because logic is written in two styles.

### Confirmation

`a and b`, `a or b`, `!a` and `a != b` run; `&&`, `||` and `not` are refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
