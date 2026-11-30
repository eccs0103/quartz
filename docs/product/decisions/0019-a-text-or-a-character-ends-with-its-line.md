---
status: accepted
date: 2026-11-30
decision-makers: project author
---

# A text or a character ends with its line

## Context and Problem Statement

A text in quotes could run over several lines, so one forgotten quote swallowed the code below it, up to the next quote.

## Considered Options

1. A text ends with its line
2. A text may run over several lines

## Decision Outcome

Chosen option: "A text ends with its line", because a line break must end it.

### Consequences

- Good, because a forgotten quote is reported at the line that has it.
- Good, because the editor and Quartz read a script the same way.
- Bad, because a script that breaks a line inside a text stops working (allowed before 1.0, see [0011](0011-before-1-0-a-release-may-break-old-scripts.md)); it writes `\n` instead.

### Confirmation

A script with a line break between the two quotes is refused with the line and column of the first quote; `"one\ntwo"` still writes two lines.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
