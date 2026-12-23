---
status: superseded by 0038
date: 2026-12-03
---

# Built-in names are full words, and each operation lives where it belongs

## Context

The names and homes came from JavaScript: `Math.sqrt`, `array.join(",")`. The aim is good use and the right place at once.

## Decision

- Every name is a full word: `square_root`, `arctangent`, `maximum_value`. `pi`, `e` and `tau` keep their names.
- An operation that works on one value lives on that value: `text.trim()`.
- One that builds a value out of many lives on the type it builds: `String.join(", ", names)`.
- One that calculates with numbers lives on `Math`, and one that makes a random value on `Random`.
- A constant lives on its type or is a keyword: `Number.epsilon()`, `nan`.
- A range, random or counted, is a sequence.
