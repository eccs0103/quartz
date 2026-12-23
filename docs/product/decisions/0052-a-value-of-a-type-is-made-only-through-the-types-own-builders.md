---
status: accepted
date: 2026-12-17
related: [0038, 0055, 0059, 0062, 0066, 0073]
---

# A value of a type is made only through the type's own builders

## Decision

- Every type is written `Counter(count Number) { … }`, with parentheses even when it takes nothing.
- Its data take their values from those parameters: `_count Number : count;`.
- That constructor is always private, with no mark: `Counter(3)` outside the type is refused as not accessible.
- Values reach the outside only through the type's static builders, which call `this(…)`: `static start(count Number) Counter return this(count);`.
