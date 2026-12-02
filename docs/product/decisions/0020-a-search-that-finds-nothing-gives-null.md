---
status: accepted
date: 2026-12-02
decision-makers: project author
---

# A search that finds nothing gives null

## Context and Problem Statement

Quartz now searches inside texts and arrays: `"Hello".index_of("l")`, `[5, 1, 4].index_of(4)`. A search must say what it gives when the value is not there.

## Considered Options

1. The search gives `null`, and its type is `Number?`
2. The search gives `-1`, as in C# and JavaScript

## Decision Outcome

Chosen option: "The search gives `null`", because a made-up number would pass as a real position.

### Consequences

- Good, because the script must handle the missing case before it uses the position (see [0017](0017-null-is-a-type-and-nullable-is-the-only-union.md)).
- Good, because `-1` can never be used as a position by mistake.
- Bad, because a found position needs `get_value()` before arithmetic, unlike in C# or JavaScript.

### Confirmation

`"Hello".index_of("z")` writes `null`; `"Hello".index_of("l")` writes `2`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
