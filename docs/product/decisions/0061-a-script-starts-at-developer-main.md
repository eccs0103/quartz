---
status: accepted
date: 2026-12-17
related: [0014, 0026, 0055, 0070]
---

# A script starts at `Developer.main()`

## Decision

- A script runs the static operation `main()` of its type `Developer`: `Developer() { static main() Null { … } }`.
- A script without it is refused before it runs.
