---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# A character is not a one-letter text

## Context and Problem Statement

Some languages treat one letter as a text of length one, and many treat almost everything as text.

## Considered Options

1. `Character` is its own type; a text is an array of characters
2. A character is a text of length one

## Decision Outcome

Chosen option: "`Character` is its own type", because a text is an array of characters, just as a number is not an array holding one number.

### Consequences

- Good, because each operation says exactly what it takes and gives.
- Bad, because `'a'` and `"a"` are different values that the author must tell apart.

### Confirmation

`'a'` is a `Character`, `"a"` is a `String`; `"ab"[0]` gives the `Character` `'a'`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `global.header.qrz` (`String from ImmutableArray<Character>`)
