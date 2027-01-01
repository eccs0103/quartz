---
status: accepted
date: 2027-01-01
supersedes: [0068]
related: [0046, 0070]
---

# Quartz ships four modules, without a `LinkedList`

## Context

`containers` also held `LinkedList` and its nodes, and an operation could have a lone `;` as its body.

## Decision

| Module        | Holds                                                                        | Written in            |
| ------------- | ---------------------------------------------------------------------------- | --------------------- |
| (core)        | numbers, texts, characters, booleans, arrays, sequences, `Iterator`, `Error` | the interpreter       |
| `environment` | `Console`, `Clock`, `File`, `Process`, `Entropy`: what the host gives        | the interpreter       |
| `generators`  | `Random`                                                                     | Quartz, like a script |
| `containers`  | `Pair`, `List`, `Set`, `Map`, `Stack`, `Queue`                               | Quartz, like a script |

- The core needs no import; the others are imported: `from "environment" use { Console };`.
- `environment` is the contract with the host: another host gives the same names with its own insides, and the libraries do not change.
- There is no `LinkedList`.
- The body of an operation is a block in braces or one `return`: `length() Number return this._length;`. A lone `;` is refused; an empty body is `{ }`.
- A library written in Quartz is slower than one built in, about 2.6 times for `Random`.
