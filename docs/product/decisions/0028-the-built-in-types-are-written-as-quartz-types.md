---
status: superseded by 0054
date: 2026-12-03
decision-makers: project author
---

# The built-in types are written as Quartz types

## Context and Problem Statement

The built-in types were partly made by machinery: one helper made many operations at once, and loops made overloads for several element types. What existed could only be learned from the headers, not from the way the types were written.

## Considered Options

1. Keep the machinery that makes many operations at once
2. Every built-in operation is declared one by one, exactly as a script would declare it; only its body is written outside Quartz

## Decision Outcome

Chosen option: "every built-in operation is declared one by one, as a script would", because the built-in types are then real Quartz types whose bodies Quartz cannot express yet. The headers show everything that exists, line for line, in the order it is written.

Next step, not done yet: the declarations move into Quartz header files, and the bodies written outside Quartz are linked to them.

### Consequences

- Good, because a built-in type reads like a script, and the headers are its exact outline.
- Good, because a built-in part can later be rewritten in Quartz one operation at a time.
- Bad, because overloads that differ only by element type are written out each time, until operations can take a type.

### Confirmation

`quartz --header` lists every overload of `String.join`, `Random.item` and `Random.shuffle` separately, in the order they are declared.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
