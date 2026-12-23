---
status: accepted
date: 2026-12-21
decision-makers: project author
---

# A script declares template types

## Context and Problem Statement

Only built-in types could take other types, `Array<Number>`. A script could not write its own `Node<Content>` or `Pair<First, Second>`, so containers and similar types were out of reach for script authors.

## Considered Options

1. Template types stay built-in only
2. A script declares template types on the type line, `Node<C>(content C) { … }`

## Decision Outcome

Chosen option: "A script declares template types on the type line".

- The names in angle brackets stand for types the user picks: `Node<Number>`, `Pair<String, Number>`.
- A template type may extend another one, `Labeled<C> from Box<C>(content)`.
- A wrong content type is refused where it is written, like any other type mistake.
- Quartz's own templates name their types with one letter (`Array<C>`, `Map<K, V>`); scripts may name them freely. The one-letter habit holds until a better naming is chosen.

### Consequences

- Good, because a script can build its own containers with the same strictness as built-in ones.
- Bad, because one-letter names say less than full words.

### Confirmation

A script with `Node<C>(content C, next Nullable<Node<C>>)` builds a chain of numbers and a chain of texts; `Node<Number>.of("a")` is refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
