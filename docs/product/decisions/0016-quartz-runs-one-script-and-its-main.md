---
status: superseded by 0027
date: 2026-11-30
decision-makers: project author
---

# Quartz runs one script and its main

## Context and Problem Statement

Quartz could be given several scripts at once. They all shared one workspace, so two scripts with their own `main` could not run together, and a script without `main` ran the `main` of the script before it. This record takes over [0015](0015-run-quartz-interactively-from-files-or-from-the-web-and-get-its-types-as-files.md).

## Considered Options

1. Exactly one script is given, and it imports the rest
2. Every given script runs, each in its own workspace
3. Every given script is loaded, then one `main` runs

## Decision Outcome

Chosen option: "exactly one script is given, and it imports the rest", because a program then has one start, and a script says itself what it uses. Any other file is part of the program only when a script imports it. Quartz starts in one of three ways:

- **One script**, from a disk path or a web address: it runs the `main` of that script's workspace.
- **`--header`**: it writes the built-in types into the current folder, one file per module.
- **Anything else**, first of all no arguments: the interactive prompt.

### Consequences

- Good, because two files that each have a `main` never collide.
- Bad, because a program is one file until imports of other files exist.
- Bad, because naming two scripts opens the prompt without saying why.

### Confirmation

One script path runs its `main`, `--header` writes `global.header.qrz` and `system.header.qrz`, and no arguments or two script paths open the prompt.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `Quartz.Presentation/Program.cs`
