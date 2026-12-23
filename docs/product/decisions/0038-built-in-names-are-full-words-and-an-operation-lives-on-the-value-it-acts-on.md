---
status: accepted
date: 2026-12-10
supersedes: [0024]
related: [0039, 0052]
---

# Built-in names are full words, and an operation lives on the value it acts on

## Context

Texts were written `text.trim()` and numbers `Math.floor(number)`: two rules for one kind of thing. One rule must hold for all of them.

## Decision

- Every name is a full word: `square_root`, `arctangent`, `maximum_value`. `pi`, `e` and `tau` keep their names.

| An operation that …                                      | Lives on                                                        |
| -------------------------------------------------------- | --------------------------------------------------------------- |
| acts on one value: asks, converts, changes or calculates | that value: `text.trim()`, `16.square_root()`                   |
| takes a second value of the same kind                    | the first one: `3.minimum(7)`, `2.power(8)`                     |
| builds a value of a type out of many values              | that type: `String.join(", ", names)`                           |
| is a constant of a type                                  | that type, or it is a keyword: `Number.pi()`, `nan`             |
| makes a random value                                     | a `Random`: `Random.shared().number()` ([0039](0039-a-random-is-a-value-and-random-shared-is-the-one-everyone-uses.md)) |

- There is no `Math`.
- A range, random or counted, is a sequence.
