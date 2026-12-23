---
status: accepted
date: 2026-12-17
related: [0044, 0046, 0072]
---

# Quartz keeps the smallest structure that covers the whole language

## Context

Quartz is a stone with one minimal, simple structure that repeats everywhere. The language is named after it.

## Decision

- Quartz is the smallest structure that covers the whole language: writing or running it needs as few special cases as possible.
- Similar parts always stay the same.

Data, parameters, loop variables and results all read `name Type` ([0044](0044-a-name-always-comes-before-its-type.md)); imports and deconstruction share one form ([0046](0046-imports-and-deconstruction-share-one-form.md)).
