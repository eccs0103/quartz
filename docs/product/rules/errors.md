# Errors

## Gives

An error leads straight to the line to fix.

## Works

- Every error names its line and column in the script.
- The first line is the error's type and its message. Each line below names one call: the script, the operation, and the line and column. The line that threw is at the top, `main` at the bottom, because nobody reads from the bottom.

```
Error: Negative -1
    at sandbox.qrz, Developer.check (line 3 column 18)
    at sandbox.qrz, Developer.main (line 6 column 21)
```

- A refused call names the type and the operation, and lists only the arguments: `No overload for 'Number.clamp' matches arguments (String, Number)`.
- An operation marked `@BlameCaller` reports its own errors at the line that called it; the mark passes up through marked callers until an unmarked line. `main` cannot carry the mark, and an operation that replaces a marked one does not inherit it.
- A script fails on purpose with `throw`, which takes only an `Error` or a type that comes from it; `throw 5;` is refused. It ends the program with the error's message and the place it happened.
- Nothing catches an error yet.

## Neighbours

- What a program gives back when it ends: [Running](running.md).
