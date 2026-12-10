---
status: superseded by 0038
date: 2026-12-03
decision-makers: project author
---

# Built-in names are full words, and each operation lives where it belongs

## Context and Problem Statement

The built-in operations took their names and homes from JavaScript: `Math.sqrt`, `Math.atan2(y, x)`, `number.lerp(min, max)`, `array.join(",")`. Short names have to be learned, and an operation on the wrong type is hard to find.

## Considered Options

1. Keep the short JavaScript names and homes
2. Every name is a full word, and one placement rule decides each home

## Decision Outcome

Chosen option: "every name is a full word, and one placement rule decides each home", because a full word explains itself and one rule tells where to look. Operation names, parameter names and constants are written out: `square_root`, `arctangent(vertical, horizontal)`, `minimum`, `maximum_value`. The constants `pi`, `e` and `tau` keep their names, because those are their real names.

| An operation that …                                         | Lives on                                    |
| ----------------------------------------------------------- | ------------------------------------------- |
| works on one value: asks about it, converts it, changes it  | that value: `text.trim()`, `number.to_string(2)` |
| builds a value of a type out of many values                 | that type: `String.join(", ", names)`       |
| calculates with numbers                                     | `Math`: `Math.wrap(value, 5)`, `Math.sum(values)` |
| makes a random value                                        | `Random`: `Random.range(0, 10)`             |
| is a constant of a type                                     | that type or a keyword: `Number.epsilon()`, `nan` |

A range, random or counted, is a sequence: `Random.range` gives `Sequence<Number>`, like `Iterator.range`.

### Consequences

- Good, because a script reads as words, and an author finds an operation from what it does.
- Good, because each operation has one home: `clamp` lives only in `Math`.
- Bad, because old scripts that use the short names stop working (allowed by [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).
- Bad, because `String.join` takes arrays of booleans, numbers, characters and texts only, not arrays of arrays.

### Confirmation

`Math.square_root(16)` writes `4`; `String.join("-", [1, 2])` writes `1-2`; `Math.sqrt` and `[1, 2].join("-")` are refused.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `runtime.test.qrz` sections 15 to 19
