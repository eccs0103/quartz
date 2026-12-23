---
status: accepted
date: 2026-12-21
decision-makers: project author
---

# A script gets its arguments and talks to its host

## Context and Problem Statement

`quartz --path <path>` took nothing else, and a script could not read the time, read or write a file, or end with a code of its own.

## Considered Options

1. The call stays `quartz --path <path>`; no host access beyond the console
2. The call passes arguments, and `environment` gives the host

## Decision Outcome

Chosen option: "The call passes arguments, and `environment` gives the host".

- `quartz` has three overloads: the prompt, `--path <path> [arguments…]` and `--header`; any other call is an error.
- `Process.arguments()` gives the arguments after the path; `Process.exit(code)` ends the program with that code.
- `Clock.now()` gives milliseconds since 1970 UTC.
- `File.read(path)` and `File.write(path, text)` start a short path from the folder `quartz` was run from, as C#, Node and Python do; a missing file is reported as `File '…' was not found`.

### Consequences

- Good, because a script can be a real tool on the command line.
- Bad, because a script read from a web address resolves its files from the caller's folder, not its own.

### Confirmation

`quartz --path s.qrz a b` with `Console.write(Process.arguments())` writes `[a, b]`.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
- Supersedes [0027](0027-quartz-is-called-like-an-operation-with-three-overloads.md).
