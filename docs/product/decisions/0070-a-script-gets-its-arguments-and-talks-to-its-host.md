---
status: accepted
date: 2026-12-21
supersedes: [0027]
related: [0026, 0041, 0061, 0075]
---

# A script gets its arguments and talks to its host

## Decision

- `quartz` is called like an operation with three overloads; any other call names them and stops with a failure.

| Call                                | Does                                                                    |
| ----------------------------------- | ----------------------------------------------------------------------- |
| `quartz`                            | opens the prompt; an empty line runs the program typed so far           |
| `quartz --path <path> [arguments…]` | runs one script, from disk or from a web address                        |
| `quartz --header`                   | writes the built-in types into the current folder, one file per module  |

- `Process.arguments()` gives the arguments after the path: `quartz --path s.qrz a b` gives `[a, b]`. `Process.exit(code)` ends the program with that code.
- `Clock.now()` gives milliseconds since 1970 UTC.
- `File.read(path)` and `File.write(path, text)` start a short path from the folder `quartz` was run from; a missing file is reported as `File '…' was not found`.
