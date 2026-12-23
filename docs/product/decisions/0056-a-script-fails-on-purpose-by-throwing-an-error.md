---
status: accepted
date: 2026-12-17
related: [0064]
---

# A script fails on purpose by throwing an Error

## Decision

- `throw` takes only an `Error` or a type that comes from it; `throw 5;` is refused.
- It ends the program with the error's message and the place it happened.
- Nothing catches an error yet.
