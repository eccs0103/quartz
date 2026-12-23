---
status: rejected
date: 2026-12-17
related: [0049]
---

# Named and optional arguments

## Decision

- Arguments are given in order, all of them; `Console.write(value: 3)` is refused.
- A parameter has no default value; `fill(count Number : 0)` is refused.
- An optional input is written as one more overload.
- A parameter never declares data of its type by itself.
