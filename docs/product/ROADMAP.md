# Roadmap

Updated 2026-12-24

## Next

- Built-in bodies compiled again for a program whose own type extends a built-in or library type, so an inherited body sees the child value.

## Later

- Array literals that take their declared type: `values Array<Number> : [];` and `maybe Array<Nullable<Number>> : [1, null];` are refused today, so no script can hold an empty typed array or an `Array<Nullable<Type>>`.
- Imports from another file, so that a program can have more than one ([0070](decisions/0070-a-script-gets-its-arguments-and-talks-to-its-host.md)).
- How a script's own type says that its value already decides `and` or `or`, once operator overloading is built ([0033](decisions/0033-a-type-takes-part-in-and-and-or-through-operations-named-and-and-or.md)).
- Getters and setters: operations used like data. `pi`, `e` and `Random.shared` stay operations, `Number.pi()`, until then, and become `Number.pi` after (proposed).
- Private operations inside a type, next to today's public ones ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Interfaces or other kinds of type in a module ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
- Imports from a type: `from Console use { write }` brings single operations of a type into a module ([0046](decisions/0046-imports-and-deconstruction-share-one-form.md); proposed, [draft](../../.drafts/oop-bubble-sort.qrz)).
- Extension operations: add an operation to an existing type, such as `array.bubble_sort()` (proposed, [draft](../../.drafts/oop-bubble-sort.qrz)).
- Sum, mean, minimum and maximum of an array or a sequence of numbers, once an operation can be declared for one kind of content ([0038](decisions/0038-built-in-names-are-full-words-and-an-operation-lives-on-the-value-it-acts-on.md)).
- Inline operations passed as values, such as `map((part) return part to Number)` (proposed, [draft](../../.drafts/oop-bubble-sort.qrz)).
- Conversions written as `value to Type`, and an `Integer` type (proposed, [draft](../../.drafts/oop-bubble-sort.qrz)).
- Case changes on texts: `to_title_case`, `to_camel_case`, `to_snake_case`, `to_kebab_case` and others.
- `item` and `shuffle` of a `Random` for arrays of any type, once operations can take a type.
- How a type is passed as a value ([0073](decisions/0073-a-type-uses-its-own-data-and-operations-only-through-this.md)).
- A mark for builders, open ([0052](decisions/0052-a-value-of-a-type-is-made-only-through-the-types-own-builders.md)).
- Catching an error that a script throws, design open; the word `throw` may still change ([0056](decisions/0056-a-script-fails-on-purpose-by-throwing-an-error.md)).
- Which overload runs when a template one and a direct one both fit, `f<T>(value T)` and `f(value Number)` called as `f(3)` ([0053](decisions/0053-named-and-optional-arguments.md)).
- A required `_` in front of data, possible ([0060](decisions/0060-a-type-has-one-list-of-names-and-an-underscore-is-only-a-habit.md)).
- `MutableArray` leaves the core for its own place; it sits there for now ([0067](decisions/0067-an-array-is-read-only-and-mutablearray-changes.md)).
- Operations named by signs (`[+]`, `[]`, `[...]`) in scripts, through extensions; until then containers read with `get`, `set` and `values()`.
- An `export` that hides a module's helper types, such as `Permutation` and `Walk` ([0068](decisions/0068-quartz-ships-four-modules.md)).
- File paths that start from the script's own folder, as TypeScript imports do ([0070](decisions/0070-a-script-gets-its-arguments-and-talks-to-its-host.md)).
- Faster `Set` and `Map` once every value can give a hash; today they search one by one ([0068](decisions/0068-quartz-ships-four-modules.md)).
- A refused call that names the one argument that does not fit, as C# and TypeScript do ([0071](decisions/0071-a-refused-call-names-the-type-and-operation.md)).
- The core written in Quartz once an operation can be declared native in a script ([0068](decisions/0068-quartz-ships-four-modules.md)).
- An `environment` for other hosts, such as a browser, with the same names and its own insides ([0068](decisions/0068-quartz-ships-four-modules.md)).
