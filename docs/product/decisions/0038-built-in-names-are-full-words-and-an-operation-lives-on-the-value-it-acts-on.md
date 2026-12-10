---
status: accepted
date: 2026-12-10
decision-makers: project author
---

# Built-in names are full words, and an operation lives on the value it acts on

## Context and Problem Statement

[0024](0024-built-in-names-are-full-words-and-each-operation-lives-where-it-belongs.md) placed operations by a table whose rows overlapped: `Math.sum(values)` worked on one value, the array, but also calculated with numbers. Texts were written `text.trim()`, numbers `Math.floor(number)`: two rules for one kind of thing.

## Considered Options

1. Keep `Math` for every calculation (C# before .NET 7, TypeScript)
2. Every calculation is a static operation of `Number` (C# since .NET 7)
3. An operation lives on the value it acts on; only constants and builders are static (Rust, Swift)

## Decision Outcome

Chosen option: "an operation lives on the value it acts on", because one rule then holds for numbers, characters and texts alike, and no type exists only to hold operations. Names stay full words, as in [0024](0024-built-in-names-are-full-words-and-each-operation-lives-where-it-belongs.md): `square_root`, `arctangent`, `minimum`, `maximum_value`; `pi`, `e` and `tau` keep their real names.

| An operation that …                                         | Lives on                                                |
| ----------------------------------------------------------- | ------------------------------------------------------- |
| acts on one value: asks, converts, changes or calculates    | that value: `text.trim()`, `16.square_root()`           |
| takes a second value of the same kind                       | the first one: `3.minimum(7)` is the smaller of `3` and `7`, `2.power(8)` |
| builds a value of a type out of many values                 | that type: `String.join(", ", names)`                   |
| is a constant of a type                                     | that type or a keyword: `Number.pi()`, `Number.epsilon()`, `nan` |
| makes a random value                                        | a `Random`: `Random.shared().number()` ([0039](0039-a-random-is-a-value-and-random-shared-is-the-one-everyone-uses.md)) |

`Math` is gone. A range, random or counted, is a sequence, as before.

### Consequences

- Good, because one rule tells where to look, for every type.
- Good, because `clamp`, `minimum` and `maximum` on characters live on characters.
- Bad, because `2.power(8)` and `vertical.arctangent(horizontal)` read less like school math than `Math.power(2, 8)`.
- Bad, because every script that used `Math` stops working (allowed by [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).
- Bad, because the sum, mean, minimum and maximum of an array or a sequence are gone: they act on an array that holds numbers, and an operation cannot yet be declared for one kind of content only (roadmap).

### Confirmation

`16.square_root()` writes `4`; `3.minimum(7)` writes `3`; `Number.pi()` writes `3.141592653589793`; `Math.square_root(16)` and `[1, 2].sum()` are refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
