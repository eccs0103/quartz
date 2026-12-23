---
status: accepted
date: 2026-12-21
related: [0072]
---

# A script declares template types

## Decision

- A script writes a template type on the type line: `Node<C>(content C) { … }`. The names in angle brackets stand for types the user picks: `Node<Number>`.
- A template type may extend another one: `Labeled<C> from Box<C>(content)`.
- A wrong type is refused where it is written: `Node<Number>.of("a")`.
- Quartz's own templates name their types with one letter, `Map<K, V>`, until a better naming is found; scripts name them freely.
