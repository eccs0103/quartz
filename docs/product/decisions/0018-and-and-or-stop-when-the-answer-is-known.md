---
status: accepted
date: 2026-11-30
decision-makers: project author
---

# And and or stop when the answer is known

## Context and Problem Statement

`&` and `|` look like the operators of other languages that always use both sides or work bit by bit. Authors need to know which ones they are.

## Considered Options

Only this option is recorded.

## Decision Outcome

Chosen option: "`&` and `|` are the logical *and* and *or*", written `&&` and `||` in other languages. The right side runs only when the left side has not decided the answer. Quartz has no operators that work bit by bit.

### Consequences

- Good, because a check can guard what follows it: `s != null & s.length() > 0` is safe.
- Bad, because an author who expects both sides to run is surprised.

### Confirmation

Once it ships: `false & f()` and `true | f()` never run `f`. Today's release still runs both sides.

## More Information

- Confidence: Stated for `&`; Inferred for `|`, its counterpart
- Evidence: owner decision in conversation (local); `Quartz.Application/Evaluating/Evaluator.cs` (today's behaviour)
