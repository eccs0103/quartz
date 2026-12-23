---
status: accepted
date: 2026-12-17
supersedes: [0005]
related: [0025]
---

# Types are strict for good, and built-in constants cannot be overwritten

## Context

JavaScript shows what loose types do: a text quietly turns into something else, an array for example.

## Decision

- Types are strict for good; Quartz will never be loosely typed.
- Every value keeps its declared type: `x Number : "a";` is refused.
- Built-in constants cannot be overwritten.
