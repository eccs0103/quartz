---
status: accepted
date: 2026-12-20
supersedes: [0058]
related: [0007, 0056]
---

# An error starts with its type and message, then lists the calls from the throw outward

## Context

The description of an error must help to find and understand it as fast as possible. Nobody reads from the bottom.

## Decision

- The first line is the error's type and its message.
- Each line below names one call: the script, the operation, and the line and column. The line that threw is at the top, `main` at the bottom.
- An operation marked `@BlameCaller` reports its own errors at the line that called it; the mark passes up through marked callers until an unmarked line.
- `main` cannot carry the mark, and an operation that replaces a marked one does not inherit it.

```
Error: Negative -1
    at sandbox.qrz, Developer.check (line 3 column 18)
    at sandbox.qrz, Developer.main (line 6 column 21)
```
