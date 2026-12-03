---
status: accepted
date: 2026-12-03
decision-makers: project author
---

# A text or a character knows nine escapes

## Context and Problem Statement

A `\` in a text or a character was meant to take any character after it, but a few letters, such as `\q`, stopped the script with no line and column, and others, such as `A`, silently became a different character.

## Considered Options

1. Nine escapes are known, and any other `\` is refused
2. Any character after `\` stands for itself

## Decision Outcome

Chosen option: "Nine escapes are known, and any other `\` is refused", because a mistyped escape is a mistake and Quartz reports mistakes early.

### Consequences

- Good, because the nine escapes are few to learn: `\n` (new line), `\t` (tab), `\r` (carriage return), `\0` (character zero), `\\`, `\"`, `\'`, `\{` and `\}`.
- Good, because a mistyped escape such as `\q` is reported at its line and column instead of stopping Quartz or printing something else ([0007](0007-every-error-says-where-in-the-script-it-happened.md)).
- Bad, because `A`, `\x41` and `\101` no longer write `A` (allowed before 1.0, see [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).

### Confirmation

`"tab[\t] quote[\"] brace[\{\}]"` writes a tab, a quote and both braces; `"a\qb"` is refused at the line and column of its `\`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `grammar.ebnf` rule `Escape`; `runtime.test.qrz` section 4.
