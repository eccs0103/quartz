# Roadmap

Updated 2026-11-30

## Next

- The `system` module: the types `Console`, `Iterator` and `Math`, brought in by `from "system" use { Console };`. It takes the place of the built-in `read`, `write`, `range`, `pi` and `e` ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Scripts hold only types; operations move into types ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Quartz starts only the script it is given; the rest joins by import ([0016](decisions/0016-quartz-runs-one-script-and-its-main.md)).
- `&` and `|` stop when the answer is known ([0018](decisions/0018-and-and-or-stop-when-the-answer-is-known.md)).

## Later

- Imports from another file, so that a program can have more than one ([0016](decisions/0016-quartz-runs-one-script-and-its-main.md)).
- The words `and` and `or` in place of `&` and `|` (owner idea in conversation, local; proposed, not final).
- Types written in scripts, such as `Developer { main() … }`, with instances, `this` and private data ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- The `system` module written in Quartz, once scripts can write types. Only parts Quartz can really express: first `range` and an array's `to_string`, then `map` and `split`. A part that would only rename a built-in one stays built in (owner decision in conversation, local).
- Getters and setters: operations used like data. A getter that only returns a fixed value, such as `@Getter pi() Number return 3.14;`, counts as fixed data. `pi` and `e` stay operations, `Math.pi()`, until then, and become `Math.pi` after (owner idea in conversation, local; proposed, not final).
- Private operations inside a type, next to today's public ones ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Interfaces or other kinds of type in a module ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Imports from a type: `from Console use { write }` brings single operations of a type into a module (`.drafts/oop-bubble-sort.qrz`, proposed).
- Extension operations: add an operation to an existing type, such as `array.bubble_sort()` (`.drafts/oop-bubble-sort.qrz`, proposed).
- Inline operations passed as values, such as `map((part) return part to Number)` (`.drafts/oop-bubble-sort.qrz`, proposed).
- Conversions written as `value to Type`, and an `Integer` type (`.drafts/oop-bubble-sort.qrz`, proposed).
