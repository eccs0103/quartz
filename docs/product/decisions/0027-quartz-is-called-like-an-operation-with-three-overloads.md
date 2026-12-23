---
status: superseded by 0070
date: 2026-12-03
decision-makers: project author
---

# Quartz is called like an operation with three overloads

## Context and Problem Statement

Quartz guessed what its arguments meant: one argument was a script, `--header` wrote headers, and anything else opened the prompt (see [0016](0016-quartz-runs-one-script-and-its-main.md)). A mistyped call silently waited at the prompt. This record takes over 0016, and the sentence of [0026](0026-the-prompt-runs-a-whole-program-when-an-empty-line-ends-it.md) about naming several scripts.

## Considered Options

1. Keep guessing, and open the prompt for anything unknown
2. `quartz` is called like a Quartz operation with overloads, and a call that matches none is an error

## Decision Outcome

Chosen option: "`quartz` is called like an operation with overloads", because a script author already knows how overloads work, and a wrong call is then reported instead of guessed.

| Call                    | Does                                                            |
| ----------------------- | --------------------------------------------------------------- |
| `quartz`                | opens the prompt; an empty line runs the program typed so far   |
| `quartz --path <path>`  | runs the `main` of one script, from disk or from a web address  |
| `quartz --header`       | writes the built-in types into the current folder, one file per module |

Any other call names the three forms and stops with a failure.

### Consequences

- Good, because a mistyped call never waits silently at the prompt.
- Good, because a program still has one start: other files join only by import, as 0016 decided.
- Bad, because `quartz script.qrz` no longer works; it is `quartz --path script.qrz` (allowed by [0011](0011-before-1-0-a-release-may-break-old-scripts.md)).

### Confirmation

`quartz a.qrz` writes "No overload of quartz takes (a.qrz)" and the three forms; `quartz --path runtime.test.qrz` runs the script.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local); `README.md` (Running)
