# Roadmap

Updated 2026-12-17

## Next

- Scripts hold only types; operations move into types ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- `throw` with an `Error`, no catch yet ([0056](decisions/0056-a-script-fails-on-purpose-by-throwing-an-error.md)); open: how a script builds its `Error`, and which line an error thrown inside a built-in names.
- The `global` and `system` modules written in Quartz, bodies included; only what Quartz cannot express stays native ([0054](decisions/0054-built-in-types-are-written-in-quartz-and-only-what-quartz-cannot-express-is-native.md)).

## Later

- Array literals that take their declared type: `values Array<Number> : [];` and `maybe Array<Nullable<Number>> : [1, null];` are refused today, so no script can hold an empty typed array or an `Array<Nullable<Type>>` (owner decision in conversation, local; reminder from the 2026-12-09 test findings).
- Imports from another file, so that a program can have more than one ([0027](decisions/0027-quartz-is-called-like-an-operation-with-three-overloads.md)).
- How a script's own type says that its value already decides `and` or `or`, once operator overloading is built ([0030](decisions/0030-and-and-or-are-the-only-logic-operators.md)).
- Types written in scripts, such as `Developer { main() … }`, with instances, `this` and private data ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Getters and setters: operations used like data. A getter that only returns a fixed value, such as `@Getter pi() Number return 3.14;`, counts as fixed data. `pi`, `e` and `Random.shared` stay operations, `Number.pi()`, until then, and become `Number.pi` after (owner idea in conversation, local; proposed, not final).
- Private operations inside a type, next to today's public ones ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Interfaces or other kinds of type in a module ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Imports from a type: `from Console use { write }` brings single operations of a type into a module (`.drafts/oop-bubble-sort.qrz`, proposed).
- Extension operations: add an operation to an existing type, such as `array.bubble_sort()` (`.drafts/oop-bubble-sort.qrz`, proposed).
- Sum, mean, minimum and maximum of an array or a sequence of numbers, once an operation can be declared for one kind of content (extension syntax) ([0038](decisions/0038-built-in-names-are-full-words-and-an-operation-lives-on-the-value-it-acts-on.md)).
- Inline operations passed as values, such as `map((part) return part to Number)` (`.drafts/oop-bubble-sort.qrz`, proposed).
- Conversions written as `value to Type`, and an `Integer` type (`.drafts/oop-bubble-sort.qrz`, proposed).
- Case changes on texts, as in Adaptive Extender: `to_title_case`, `to_camel_case`, `to_snake_case`, `to_kebab_case` and others (owner decision in conversation, local).
- `item` and `shuffle` of a `Random` for arrays of any type, once operations can take a type (owner decision in conversation, local).
- A `Random` of your own, made by constructors: without a seed (like `Random.shared()`) or with a seed, which gives the same numbers every run ([0039](decisions/0039-a-random-is-a-value-and-random-shared-is-the-one-everyone-uses.md)).
- Containers: a growable `List`, and `Dictionary`, `Set`, `Queue`, `Stack`, in a `containers` module; `Array` stays fixed-length, as in C#. An array literal `[1, 2, 3]` may take the type of the data it fills, as C# collection expressions do (owner idea in conversation, local; proposed, not final).
- What `this` means in static and instance operations, and how a type is passed as a value; static operations are marked with `static` ([0055](decisions/0055-a-static-operation-is-marked-with-the-word-static.md)).
- Catching an error that a script throws ([0056](decisions/0056-a-script-fails-on-purpose-by-throwing-an-error.md)). Design open (owner, in conversation, local).
