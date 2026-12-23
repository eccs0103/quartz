---
status: accepted
date: 2026-12-21
supersedes: [0054]
related: [0046, 0070]
---

# Quartz ships four modules

## Context

The built-in types lived in the core and in one `system` module that mixed the console with `Random`.

## Decision

| Module        | Holds                                                                        | Written in            |
| ------------- | ---------------------------------------------------------------------------- | --------------------- |
| (core)        | numbers, texts, characters, booleans, arrays, sequences, `Iterator`, `Error` | the interpreter       |
| `environment` | `Console`, `Clock`, `File`, `Process`, `Entropy`: what the host gives        | the interpreter       |
| `generators`  | `Random`                                                                     | Quartz, like a script |
| `containers`  | `Pair`, `List`, `Set`, `Map`, `Stack`, `Queue`, `LinkedList`                 | Quartz, like a script |

- The core needs no import; the others are imported: `from "environment" use { Console };`.
- `environment` is the contract with the host: another host gives the same names with its own insides, and the libraries do not change.
- A body that is only `;` is an empty body everywhere.
- A library written in Quartz is slower than one built in, about 2.6 times for `Random`.
