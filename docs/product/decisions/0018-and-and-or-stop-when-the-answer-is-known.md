---
status: superseded by 0029
date: 2026-11-30
decision-makers: project author
---

# And and or stop when the answer is known

## Context and Problem Statement

`&` and `|` look like the operators of other languages that always use both sides or work bit by bit. Authors need to know which ones they are.

## Considered Options

1. `&` and `|` are the `&&` and `||` of other languages: the right side runs only when the left side has not decided the answer
2. `&` and `|` always run both sides, and new words `and` and `or` stop when the answer is known

## Decision Outcome

Not decided. Until it is, `&` and `|` run both sides, as today.

### Consequences

- With option 1, a check guards what follows it: `s != null & s.length() > 0` is safe.
- With option 2, that line stays unsafe, and its safe form is written with `and`.

### Confirmation

Today, `false & f()` and `true | f()` run `f`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `Quartz.Application/Evaluating/Evaluator.cs` (today's behaviour)
