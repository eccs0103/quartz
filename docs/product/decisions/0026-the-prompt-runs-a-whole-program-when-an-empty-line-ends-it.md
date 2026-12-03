---
status: accepted
date: 2026-12-03
decision-makers: project author
---

# The prompt runs a whole program when an empty line ends it

## Context and Problem Statement

The prompt ran every line as a whole program and looked for its `main`. A program must open with imports and hold its code inside operations (see [0014](0014-a-module-holds-only-types-and-may-open-with-imports.md)), so one line could almost never run. Naming two scripts opened the prompt without a word (see [0016](0016-quartz-runs-one-script-and-its-main.md)), and a script that could not be read was reported up to three times, or crashed on an empty path.

## Considered Options

1. Each line is one program, as before
2. Lines are collected until an empty line, then run as one program and its `main`
3. Each line runs as code inside one hidden `main`

## Decision Outcome

Chosen option: "lines are collected until an empty line, then run as one program", because the prompt then follows the same rules as a file. Each program starts with nothing declared, so two programs may each have their own `main`. When Quartz opens the prompt because it was given several scripts, it says so first. A script that cannot be read is reported once, with the reason.

### Consequences

- Good, because what works in a file works at the prompt, and the reverse.
- Good, because a mistake in one program does not stay behind for the next one.
- Bad, because even a one-line program needs its import, its `main` and an empty line.

### Confirmation

Typing `from "system" use { Console };`, `main() Null { Console.write(1); }` and an empty line writes `1`. `quartz missing.qrz` writes one line that names the file.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `README.md` (Running)
