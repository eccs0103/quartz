---
status: superseded by 0014
date: 2026-11-30
supersedes: [0012]
---

# Each level of a program holds only its own kind of thing

## Decision

- **A file (module)** holds only types: classes now, interfaces or other kinds of type if they come later.
- **A type** holds only operations and variables. Its operations are public for now; its variables are private.
- **An operation** holds only running code and its own variables. It never holds another operation or a type.
