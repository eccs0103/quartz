---
status: accepted
date: 2026-12-03
decision-makers: project author
---

# A text takes data in braces

## Context and Problem Statement

Putting data into a text took a chain of `+` and `to_string()`, such as `"age " + age.to_string()`. Other languages solve this with several kinds of text, each with its own mark in front, and Quartz wants few rules to learn.

## Considered Options

1. Every text takes data in braces, with no mark in front
2. A marked text, such as `t"…"`, `f"…"` or `$"…"`, beside the plain one

## Decision Outcome

Chosen option: "Every text takes data in braces, with no mark in front", because Quartz then keeps one kind of text.

### Consequences

- Good, because `"Hello {name}, you are {age}"` reads as it prints, and any data of any type fits in the braces, a text with braces of its own included.
- Good, because there is no second kind of text: a text already ends with its line ([0019](0019-a-text-or-a-character-ends-with-its-line.md)), and `\` already writes any character.
- Good, because nothing that is not wrong is refused: empty braces `{}` simply add nothing.
- Bad, because a text that holds a real `{` must now write `\{` (allowed before 1.0, see [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).

### Confirmation

`"{age + 1}"` writes `31` when `age` is 30; `"\{name}"` writes `{name}`; `"[{}]"` writes `[]`; a `{` without its `}` is refused with its line and column.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `runtime.test.qrz` section 20.
