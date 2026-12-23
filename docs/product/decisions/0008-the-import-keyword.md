---
status: deprecated
date: 2024-08-13
---

# The import keyword

## Context

Added in 0.1.16. The keyword is gone; a module now takes names from another one with `from … use { … }`.

## Decision

- `import "path"` runs the code of another file.
