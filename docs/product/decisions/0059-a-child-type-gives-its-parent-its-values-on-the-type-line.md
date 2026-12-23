---
status: accepted
date: 2026-12-17
related: [0052, 0057, 0072]
---

# A child type gives its parent its values on the type line

## Decision

- A child names its parent with the parent's values: `BigCounter(size Number) from Counter(size * 10) { … }`.
- The parent's private constructor reaches its children.
