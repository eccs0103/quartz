# Running

## Gives

A program starts one way, wherever it is written.

## Works

- `quartz` is called like an operation with overloads; any other call names them and stops with a failure.

| Call                                | Does                                                                    |
| ----------------------------------- | ----------------------------------------------------------------------- |
| `quartz`                            | opens the prompt                                                        |
| `quartz --path <path> [arguments…]` | runs one script, from disk or from a web address                        |
| `quartz --header`                   | writes the built-in types into the current folder, one file per module  |

- A script runs the static operation `main()` of its type `Developer`: `Developer() { static main() Null { … } }`. A script without it is refused before it runs.
- The prompt collects lines until an empty line, then runs them as one program. Each program starts with nothing declared. A script that cannot be read is reported once, with the reason.
- `Process.arguments()` gives the arguments after the path: `quartz --path s.qrz a b` gives `[a, b]`. `Process.exit(code)` ends the program with that code.
- `Clock.now()` gives milliseconds since 1970 UTC.
- `File.read(path)` and `File.write(path, text)` start a short path from the folder `quartz` was run from; a missing file is reported as `File '…' was not found`.
- The header writes types as scripts do: every type line has its parentheses, `Any()` included, and every static operation starts with `static`.
- The header only describes the language. Nothing in the language exists, changes its shape or carries extra data only so that the header can be written.

## Neighbours

- How an error is shown: [Errors](errors.md).
- What the modules hold: [Library](library.md).
