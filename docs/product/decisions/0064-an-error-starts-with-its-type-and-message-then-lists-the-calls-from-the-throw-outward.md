---
status: accepted
date: 2026-12-20
decision-makers: project author
---

# An error starts with its type and message, then lists the calls from the throw outward

## Context and Problem Statement

[0058](0058-an-error-names-the-line-to-fix-and-shows-the-way-it-came.md) listed the calls outermost first and put the message last. A reader wants to find and understand an error as fast as possible: what went wrong first, then where, starting at the line that threw.

## Considered Options

1. Type and message first, then the calls with the line that threw at the top, as JavaScript and C# print them
2. The calls outermost first, the message last, as Python prints them
3. One line per call in a shape of Quartz's own

## Decision Outcome

Chosen option: "type and message first, then the calls from the throw outward", because nobody reads an error from the bottom.

- The first line is the error's type and its message: `Error: Negative -1`.
- Each line below names one call: the script, the operation, and the line and column, the line that threw at the top and `main` at the bottom.
- An operation marked `@BlameCaller` reports its own errors at the line that called it; the mark passes up through marked callers until an unmarked line.
- `main` cannot carry the mark, and an operation that replaces a marked one does not inherit it.

### Consequences

- Good, because the first line says what happened and the second says where.
- Good, because a script author can give their own checks the same helpful errors as built-ins.
- Bad, because a marked operation's own bug is first reported at its caller's line.

### Confirmation

```
Error: Negative -1
    at sandbox.qrz, Developer.check (line 3 column 18)
    at sandbox.qrz, Developer.main (line 6 column 21)
```

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); the layout follows JavaScript's and C#'s stack traces, the mark Rust's `#[track_caller]`
- Supersedes [0058](0058-an-error-names-the-line-to-fix-and-shows-the-way-it-came.md).
