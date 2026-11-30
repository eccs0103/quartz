---
status: accepted
date: 2026-11-30
decision-makers: project author
---

# Quartz runs one script and its main

## Context and Problem Statement

Quartz could be given several scripts at once. They all shared one workspace, so two scripts with their own `main` could not run together, and a script without `main` ran the `main` of the script before it. This record takes over [0015](0015-run-quartz-interactively-from-files-or-from-the-web-and-get-its-types-as-files.md).

## Considered Options

1. Like JavaScript and Python: the script that is given runs, and it imports the rest
2. Every given script runs, each in its own workspace
3. Every given script is loaded, then one `main` runs

## Decision Outcome

Chosen option: "the script that is given runs, and it imports the rest", because a program then has one start, and a script says itself what it uses. Quartz starts the first script it is given and runs the `main` of its workspace. Any other file is part of the program only when a script imports it.

The other ways to start stay as they were: an interactive prompt with no arguments, a script from a disk path or a web address, and `--header`, which writes the built-in types into the current folder, one file per module.

### Consequences

- Good, because a script means the same whatever else is named beside it.
- Good, because two files that each have a `main` never collide.
- Bad, because scripts that count on an earlier one in the same call must import it, and imports of other files do not exist yet.

### Confirmation

Once it ships: with two script paths, only the `main` of the first runs, and the second is not read. Until then, today's release runs every script it is given in one shared workspace.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `Quartz.Application/Interpreter.cs`, `Quartz.Application/Evaluating/Runtime.cs` (today's behaviour)
