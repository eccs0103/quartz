# Product vision

> For people who want to write small programs in a simple, strictly typed language, Quartz is a custom-built programming language that runs scripts from a prompt, files or the web, and catches type and `null` mistakes at the line that causes them.

Updated 2026-12-11 · [Decisions](decisions/README.md) · [Changelog](CHANGELOG.md) · [Roadmap](ROADMAP.md) · [Glossary](GLOSSARY.md)

## Target users

- Script authors: they write and run `.qrz` programs: loops, operations, arrays, text.
- Learners and tinkerers: they try small programs at the prompt.

## Needs

- A small language with few rules to learn.
- Mistakes reported early and precisely, never turned into wrong results.
- Running a script without installing anything.

## Product

- Built-in types: numbers, text, characters, booleans, read-only arrays, arrays, sequences, and nullable `Type?` values. A text is a read-only array of characters.
- Operations with typed data in and out; `if`, `while`, `for … in`, `break`, `continue`, `return`.
- A built-in `Iterator` for counting (numbers or characters, any step), a `system` module with `Console` and `Random`, and everyday operations on numbers, characters, texts and arrays (math, search, slice, sort, split, trim and more), each called on its value and in every useful shape.
- An interactive prompt, a script from disk or a web address, and `--header` (rule 5).

## Business goals

- Free and open source under GPL-3.0 (rule 1).

## Non-goals

- Free nesting: no operation inside an operation, no loose code in a module (rule 8).

## Rules in force

1. Quartz is free and open source under GPL-3.0 ([0001](decisions/0001-quartz-is-free-and-open-source-under-gpl-3-0.md)).
2. `null` exists only where the script writes it or declares `Type?`; other data starts with a value ([0004](decisions/0004-null-exists-only-where-the-script-writes-or-declares-it.md)).
3. Every value keeps its declared type, and built-in constants cannot be overwritten ([0005](decisions/0005-every-value-keeps-its-declared-type-and-built-in-constants-cannot-be-overwritten.md)).
4. Every error says where in the script it happened ([0007](decisions/0007-every-error-says-where-in-the-script-it-happened.md)).
5. `quartz` has three overloads: the prompt, `--path <path>` (one script and its `main`) and `--header`; any other call is an error ([0027](decisions/0027-quartz-is-called-like-an-operation-with-three-overloads.md)).
6. One file per platform, nothing else to install ([0010](decisions/0010-one-file-per-platform-nothing-else-to-install.md)).
7. Before 1.0, a release may break old scripts; upgrading is at the user's risk ([0011](decisions/0011-before-1-0-a-release-may-break-old-scripts.md)).
8. A module opens with imports and holds types; a type holds operations and private data; an operation holds running code and its own data ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
9. `Null` is a type that holds only `null`; `Type?` is `Type` or `Null`, the only union ([0017](decisions/0017-null-is-a-type-and-nullable-is-the-only-union.md)).
10. A text or a character ends with its line ([0019](decisions/0019-a-text-or-a-character-ends-with-its-line.md)).
11. A search that finds nothing gives `null` ([0020](decisions/0020-a-search-that-finds-nothing-gives-null.md)).
12. Built-in types and their overloads follow one standard order: simple to complex, fewer arguments first ([0036](decisions/0036-built-in-types-and-their-overloads-follow-one-standard-order.md)).
13. A text takes data in braces, `"Hello {name}"`; there is one kind of text ([0022](decisions/0022-a-text-takes-data-in-braces.md)).
14. A text or a character knows nine escapes, `\{` (a real brace) among them; any other `\` is refused ([0023](decisions/0023-a-text-or-a-character-knows-nine-escapes.md)).
15. Built-in names are full words, and an operation lives on the value it acts on, `16.square_root()`; only constants and builders live on a type ([0038](decisions/0038-built-in-names-are-full-words-and-an-operation-lives-on-the-value-it-acts-on.md)).
16. `nan` and `infinity` are words of the language, and `nan = nan` is `true` ([0025](decisions/0025-nan-and-infinity-are-words-of-the-language-and-nan-equals-nan.md)).
17. The prompt runs a whole program when an empty line ends it ([0026](decisions/0026-the-prompt-runs-a-whole-program-when-an-empty-line-ends-it.md)).
18. Every built-in operation is declared one by one, as a script would; only its body is written outside Quartz ([0028](decisions/0028-the-built-in-types-are-written-as-quartz-types.md)).
19. `and` and `or` are the only logic operators; they always stop when the answer is known, are never overloaded directly, and a type takes part through operations named `[and]` and `[or]` ([0033](decisions/0033-a-type-takes-part-in-and-and-or-through-operations-named-and-and-or.md)).
20. `a != b` always means `!(a = b)`, and `=` cannot be overridden ([0031](decisions/0031-a-not-equal-b-is-not-a-equal-b-and-equality-cannot-be-overridden.md)).
21. `Iterator.range` stops before its end, `[from, to)`, for every step, and a fractional step never drifts ([0032](decisions/0032-a-range-stops-before-its-end.md)).
22. `a <= b` always means `(a < b) or (a = b)`, and `>=` likewise ([0034](decisions/0034-a-less-or-equal-b-is-a-less-b-or-a-equal-b.md)).
23. A text and an array share a read-only array; only an array can change, and a change to a text is refused like any missing operation; an array has no `+`, a text keeps it; nothing changes an array's size, and `Array<Type>.filled` builds one of any length ([0040](decisions/0040-a-read-only-array-never-changes-size-and-an-array-of-any-length-is-built-on-its-type.md)).
24. A `Random` is a value; `Random.shared()` is the one everyone uses, and a shared value of any type is named `shared` ([0039](decisions/0039-a-random-is-a-value-and-random-shared-is-the-one-everyone-uses.md)).
25. `--header` only describes the language; nothing in the language exists or changes only to serve it ([0041](decisions/0041-the-header-only-describes-the-language-and-the-language-never-changes-to-serve-it.md)).
