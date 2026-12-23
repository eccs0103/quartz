---
status: accepted
date: 2026-12-11
related: [0062, 0070]
---

# The header only describes the language, and the language never changes to serve it

## Context

The header is a layer built on top of the language. The language must never depend on it.

## Decision

- The header reads the language as it is.
- Nothing in the language exists, changes its shape or carries extra data only so that the header can be written.
- A change that helps the header is accepted only when it is also a normal change for the language itself.
