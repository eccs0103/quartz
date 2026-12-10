# Roadmap

Updated 2026-12-10

## Next

- Scripts hold only types; operations move into types ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).

## Later

- Array literals that take their declared type: `values Array<Number> : [];` and `maybe Array<Number?> : [1, null];` are refused today, so no script can hold an empty typed array or an `Array<Type?>` (owner decision in conversation, local; reminder from the 2026-12-09 test findings).
- Imports from another file, so that a program can have more than one ([0027](decisions/0027-quartz-is-called-like-an-operation-with-three-overloads.md)).
- The built-in declarations move into Quartz header files, and their bodies written outside Quartz are linked to them ([0028](decisions/0028-the-built-in-types-are-written-as-quartz-types.md)).
- How a script's own type says that its value already decides `and` or `or`, once operator overloading is built ([0030](decisions/0030-and-and-or-are-the-only-logic-operators.md)).
- Types written in scripts, such as `Developer { main() … }`, with instances, `this` and private data ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- The `system` module written in Quartz, once scripts can write types. Only parts Quartz can really express: first `range` and an array's `to_string`, then `map` and `split`. A part that would only rename a built-in one stays built in (owner decision in conversation, local).
- Getters and setters: operations used like data. A getter that only returns a fixed value, such as `@Getter pi() Number return 3.14;`, counts as fixed data. `pi` and `e` stay operations, `Math.pi()`, until then, and become `Math.pi` after (owner idea in conversation, local; proposed, not final).
- Private operations inside a type, next to today's public ones ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Interfaces or other kinds of type in a module ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Imports from a type: `from Console use { write }` brings single operations of a type into a module (`.drafts/oop-bubble-sort.qrz`, proposed).
- Extension operations: add an operation to an existing type, such as `array.bubble_sort()` (`.drafts/oop-bubble-sort.qrz`, proposed).
- Inline operations passed as values, such as `map((part) return part to Number)` (`.drafts/oop-bubble-sort.qrz`, proposed).
- Conversions written as `value to Type`, and an `Integer` type (`.drafts/oop-bubble-sort.qrz`, proposed).
- Case changes on texts, as in Adaptive Extender: `to_title_case`, `to_camel_case`, `to_snake_case`, `to_kebab_case` and others (owner decision in conversation, local).
- A read-only array, as in TypeScript: it can be read and searched, but has no way to set, sort, fill or swap. Texts and arrays both build on it, so changing a text is refused like any missing operation instead of failing when it runs. Until then, a text is an array of characters that refuses every change (owner decision in conversation, local).
- `Random.item` and `Random.shuffle` for arrays of any type, once operations can take a type (owner decision in conversation, local).
- A `Random` with a seed, which gives the same numbers every run, once scripts can make instances (owner decision in conversation, local).
