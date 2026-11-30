---
status: superseded by 0016
date: 2026-11-30
decision-makers: project author
---

# Run Quartz interactively, from files or from the web, and get its types as files

## Context and Problem Statement

Authors want to try a line quickly, run whole scripts, and see what the language offers. Since types belong to modules ([0014](0014-a-module-holds-only-types-and-may-open-with-imports.md)), one printed list no longer says which type comes from where. This record takes over [0009](0009-run-quartz-interactively-from-files-or-from-the-web.md).

## Considered Options

1. Three ways to start, with `--header` writing one file per module
2. `--header` prints one list, with the types of a module in a named block
3. `--header` prints one list, with a comment line before the types of a module

## Decision Outcome

Chosen option: "three ways to start, with `--header` writing one file per module", because a module is a file. Quartz starts at an interactive prompt, runs scripts from a disk path or a web address, or writes its types into the current folder: the types that need no import, and one more file for each module.

### Consequences

- Good, because a reader sees which import brings a type.
- Bad, because `--header` now replaces files of the same names in the current folder.

### Confirmation

Starting with no arguments opens the prompt, two script paths run both, `--header` writes `global.header.qrz` and `system.header.qrz`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `Quartz.Application/Interpreter.cs`, `Quartz.Application/Evaluating/Reflection.cs`
