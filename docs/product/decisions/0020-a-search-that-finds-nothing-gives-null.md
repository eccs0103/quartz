---
status: accepted
date: 2026-12-02
related: [0049, 0063]
---

# A search that finds nothing gives null

## Decision

- A search gives `null` when the value is not there, and its type is `Nullable<Number>`: `"Hello".index_of("z")` gives `null`, `"Hello".index_of("l")` gives `2`.
