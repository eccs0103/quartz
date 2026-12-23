---
status: accepted
date: 2026-12-03
related: [0051]
---

# Nan and infinity are words of the language, and nan equals nan

## Decision

- `nan` and `infinity` are words of the language, like `null`, `true` and `false`; `-infinity` is written with a minus.
- They cannot be overwritten or used as names.
- `nan = nan` is `true`, so `value = nan` is the check: `0 / 0 = nan` gives `true`.
