---
status: superseded by 0015
date: 2024-08-13
decision-makers: project author
---

# Run Quartz interactively, from files or from the web

## Context and Problem Statement

Authors want to try a line quickly, run whole scripts, and see what the language offers.

## Considered Options

1. Three ways to start: an interactive prompt; one or more scripts, from a disk path or a web address; `--header` to print every built-in type

## Decision Outcome

Chosen option: "three ways to start". Only this option is recorded.

### Consequences

- Good, because trying, running and exploring need no extra tools.
- Bad, because none is recorded.

### Confirmation

Starting with no arguments opens the prompt, two script paths run both, `--header` prints the type list.

## More Information

- Confidence: Stated
- Evidence: CHANGELOG 0.1.16 (paths as launch arguments); 0.6.0 (`--header` flag); `Quartz.Presentation/Program.cs`, `Quartz.Shared/Helpers/Source.cs` (a path that is not a local file is fetched from the web)
