---
status: accepted
date: 2026-12-21
decision-makers: project author
---

# Quartz ships four modules

## Context and Problem Statement

The built-in types lived in the core and in one `system` module that mixed the console with `Random`. Nothing separated what only the host can give from what anyone could write in Quartz.

## Considered Options

1. The core and `system`, all built into the interpreter (as before)
2. The core, a host module, and libraries written in Quartz

## Decision Outcome

Chosen option: "The core, a host module, and libraries written in Quartz".

| Module        | Holds                                                                        | Written in            |
| ------------- | ---------------------------------------------------------------------------- | --------------------- |
| (core)        | numbers, texts, characters, booleans, arrays, sequences, `Iterator`, `Error` | the interpreter       |
| `environment` | `Console`, `Clock`, `File`, `Process`, `Entropy`: what the host gives        | the interpreter       |
| `generators`  | `Random`                                                                     | Quartz, like a script |
| `containers`  | `Pair`, `List`, `Set`, `Map`, `Stack`, `Queue`, `LinkedList`                 | Quartz, like a script |

- The core needs no import; the others are imported, `from "environment" use { Console };`.
- `environment` is the contract with the host: another host gives the same names with its own insides, and the libraries do not change.
- `system` is gone.

### Consequences

- Good, because what Quartz itself can express is written in Quartz and readable as an example.
- Bad, because every script importing from `system` breaks.
- Bad, because a library written in Quartz is slower than one built in: about 2.6 times for `Random`.

### Confirmation

`quartz --header` writes one file per module: `global`, `environment`, `generators`, `containers`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Supersedes [0054](0054-built-in-types-are-written-in-quartz-and-only-what-quartz-cannot-express-is-native.md): the core stays in the interpreter until operations can be declared native in Quartz; a body ending in `;` is an empty body everywhere.
