---
status: accepted
date: 2026-12-17
decision-makers: project author
---

# Quartz is free under GPL-3.0, and forks of the interpreter stay open

## Context and Problem Statement

[0001](0001-quartz-is-free-and-open-source-under-gpl-3-0.md) recorded the license without its reason.

## Considered Options

1. GPL-3.0
2. A permissive license such as MIT

## Decision Outcome

Chosen option: "GPL-3.0", because scripts written in Quartz belong to their authors with no duty to credit, while a changed copy of the interpreter must credit the project and stay open.

### Consequences

- Good, because the interpreter and every fork of it stay free.
- Bad, because a closed fork of the interpreter is not allowed.

### Confirmation

The repository's `LICENSE` holds the GPL-3.0 text.

## More Information

- Confidence: Stated
- Evidence: `LICENSE`; owner decision in conversation (local), the comparison with MIT only partly remembered; supersedes [0001](0001-quartz-is-free-and-open-source-under-gpl-3-0.md)
