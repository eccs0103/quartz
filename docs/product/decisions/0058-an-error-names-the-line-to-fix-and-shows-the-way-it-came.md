---
status: superseded by 0064
date: 2026-12-17
decision-makers: project author
---

# An error names the line to fix and shows the way it came

## Context and Problem Statement

Built-in operations are now written in Quartz, so a refusal such as `5.clamp(3, 1)` is thrown inside a built-in module. The error must still point the user at their own line, without a hidden rule that treats built-in code differently from script code.

## Considered Options

1. Lines inside the interpreter are never named
2. An operation can be marked so that its own errors name the line that called it, and every error lists the calls on its way
3. The error names the line of the throw
4. The error names the line of the throw and lists the calls on its way

## Decision Outcome

Chosen option: "a mark, plus the calls on the way", because it is the same tool for built-in and script code, and nothing is hidden.

- An operation marked this way reports its own errors at the line that called it; the mark passes up through marked callers until an unmarked line.
- `main` cannot carry the mark, and an operation that replaces a marked one does not inherit it.
- Every error prints the calls that led to it, outermost first; the last line is the message with its place.
- The mark's name is not chosen yet.

### Consequences

- Good, because a script author can give their own checks the same helpful errors as built-ins.
- Good, because a mistake inside a marked operation is still visible in the listed calls.
- Bad, because a marked operation's own bug is first reported at its caller's line.

### Confirmation

`5.clamp(3, 1)` reports the script's line; the lines above it list each call down to the throw.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); the same idea as Rust's `#[track_caller]`, with a printed call path as in Python
