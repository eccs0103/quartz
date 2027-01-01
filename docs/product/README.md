# Product vision

> For people who want to write small programs in a simple, strictly typed language, Quartz is a custom-built programming language that runs scripts from a prompt, files or the web, and catches type and `null` mistakes at the line that causes them.

Updated 2027-01-01 · [Decisions](decisions/README.md) · [Roadmap](ROADMAP.md) · [Glossary](GLOSSARY.md)

## Target users

- Script authors: they write and run `.qrz` programs: loops, operations, arrays, text.
- Learners and tinkerers: they try small programs at the prompt.

## Needs

- A small language with few rules to learn.
- Mistakes reported early and precisely, never turned into wrong results.
- Running a script without installing anything.

## Product

- Built-in types: numbers, text, characters, booleans, read-only arrays, `MutableArray`, sequences, `Nullable<Type>`; a script declares its own, template types included.
- Operations with typed data in and out; `if`, `while`, `for … in`, `break`, `continue`, `return`.
- `Iterator` for counting; modules `environment` (console, clock, files, arguments), `generators` (`Random`) and `containers` (`List`, `Map` and more); everyday operations on numbers, characters, texts and arrays.
- An interactive prompt, a script from disk or a web address, and `--header` (rule 6).

## Business goals

- Free and open source under GPL-3.0 (rule 2).

## Non-goals

- Free nesting: no operation inside an operation, no loose code in a module (rule 8).
- Named or optional arguments: overloads instead ([0053](decisions/0053-named-and-optional-arguments.md)).

## Rules in force

1. Quartz keeps the smallest structure covering the whole language; similar parts always alike ([0042](decisions/0042-quartz-keeps-the-smallest-structure-that-covers-the-whole-language.md)).
2. Quartz is free under GPL-3.0; scripts are their authors', forks of the interpreter stay open ([0050](decisions/0050-quartz-is-free-under-gpl-3-0-and-forks-of-the-interpreter-stay-open.md)).
3. `null` exists only where the script writes it or declares `Nullable<Type>`; other data starts with a value ([0004](decisions/0004-null-exists-only-where-the-script-writes-or-declares-it.md)).
4. Types are strict for good: every value keeps its declared type, and built-in constants cannot be overwritten ([0051](decisions/0051-types-are-strict-for-good-and-built-in-constants-cannot-be-overwritten.md)).
5. Every error says where in the script it happened ([0007](decisions/0007-every-error-says-where-in-the-script-it-happened.md)).
6. `quartz` has three overloads: the prompt, `--path <path> [arguments…]` and `--header`; a script reads its arguments, the clock and files, and sets its exit code ([0070](decisions/0070-a-script-gets-its-arguments-and-talks-to-its-host.md)).
7. Before 1.0, a release may break old scripts; upgrading is at the user's risk ([0011](decisions/0011-before-1-0-a-release-may-break-old-scripts.md)).
8. A module opens with imports and holds types; a type holds operations and private data; an operation holds running code and its own data ([0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md)).
9. No unions: `Nullable<Type>` holds a `Type` or points nowhere; several types mean several overloads ([0049](decisions/0049-quartz-has-no-unions-and-a-nullable-value-may-point-nowhere.md)).
10. A text or a character ends with its line ([0019](decisions/0019-a-text-or-a-character-ends-with-its-line.md)).
11. A search that finds nothing gives `null` ([0020](decisions/0020-a-search-that-finds-nothing-gives-null.md)).
12. A text takes data in braces, `"Hello {name}"`; there is one kind of text ([0022](decisions/0022-a-text-takes-data-in-braces.md)).
13. A text or a character knows nine escapes, `\{` among them; any other `\` is refused ([0023](decisions/0023-a-text-or-a-character-knows-nine-escapes.md)).
14. Built-in names are full words; an operation lives on its value, `16.square_root()`; a type holds only constants and builders ([0038](decisions/0038-built-in-names-are-full-words-and-an-operation-lives-on-the-value-it-acts-on.md)).
15. `nan` and `infinity` are words of the language, and `nan = nan` is `true` ([0025](decisions/0025-nan-and-infinity-are-words-of-the-language-and-nan-equals-nan.md)).
16. The prompt runs a whole program when an empty line ends it ([0026](decisions/0026-the-prompt-runs-a-whole-program-when-an-empty-line-ends-it.md)).
17. Four modules: the core, `environment` (the host), and `generators` and `containers` written in Quartz like any script; a body is a block or one `return`, never a lone `;` ([0075](decisions/0075-quartz-ships-four-modules-without-a-linkedlist.md)).
18. `and` and `or` are the only logic operators, always stop early, and a type joins them through `[and]` and `[or]` ([0033](decisions/0033-a-type-takes-part-in-and-and-or-through-operations-named-and-and-or.md)).
19. `a != b` always means `!(a = b)`, and `=` cannot be overridden ([0031](decisions/0031-a-not-equal-b-is-not-a-equal-b-and-equality-cannot-be-overridden.md)).
20. `Iterator.range` stops before its end, `[from, to)`, and a fractional step never drifts ([0032](decisions/0032-a-range-stops-before-its-end.md)).
21. `a <= b` always means `(a < b) or (a = b)`, and `>=` likewise ([0034](decisions/0034-a-less-or-equal-b-is-a-less-b-or-a-equal-b.md)).
22. An `Array` (and a text) is read-only; only `MutableArray<Type>` changes, made by `filled` or `copy`; no array changes size ([0067](decisions/0067-an-array-is-read-only-and-mutablearray-changes.md)).
23. A `Random` is a value; `Random.shared()` is the one everyone uses, and a shared value of any type is named `shared` ([0039](decisions/0039-a-random-is-a-value-and-random-shared-is-the-one-everyone-uses.md)).
24. `--header` only describes the language; nothing in the language exists or changes only to serve it ([0041](decisions/0041-the-header-only-describes-the-language-and-the-language-never-changes-to-serve-it.md)).
25. `:` assigns and `=` compares ([0043](decisions/0043-a-colon-assigns-and-an-equals-sign-compares.md)).
26. A name always comes before its type: `count Number`, `add(value Number) Number` ([0044](decisions/0044-a-name-always-comes-before-its-type.md)).
27. Operations and data are `snake_case`, types `PascalCase` ([0045](decisions/0045-operations-and-data-are-written-in-snake-case-types-in-pascal-case.md)).
28. Imports and deconstruction share one form, `from … use { … }` ([0046](decisions/0046-imports-and-deconstruction-share-one-form.md)).
29. `and` and `or` are words because only they stop early; `!` stays a sign ([0047](decisions/0047-and-and-or-are-words-and-not-is-a-sign.md)).
30. A character is not a one-letter text ([0048](decisions/0048-a-character-is-not-a-one-letter-text.md)).
31. A type is written `Counter(count Number) { … }`; its constructor is private, its builders call `this(…)` ([0052](decisions/0052-a-value-of-a-type-is-made-only-through-the-types-own-builders.md)).
32. A static operation is marked with the word `static` ([0055](decisions/0055-a-static-operation-is-marked-with-the-word-static.md)).
33. A script fails on purpose with `throw`, which takes only an `Error` or its children; nothing catches it yet ([0056](decisions/0056-a-script-fails-on-purpose-by-throwing-an-error.md)).
34. Every type can be extended, built-in types included; a program pays only for what it extends ([0057](decisions/0057-every-type-can-be-extended-built-in-types-included.md)).
35. An error gives its type and message, then the calls from the throw outward; `@BlameCaller` names the caller's line ([0064](decisions/0064-an-error-starts-with-its-type-and-message-then-lists-the-calls-from-the-throw-outward.md)).
36. A child gives its parent its values on the type line, `from Counter(size * 10)` ([0059](decisions/0059-a-child-type-gives-its-parent-its-values-on-the-type-line.md)).
37. A type's data and operations share one list of names; `_` is a habit ([0060](decisions/0060-a-type-has-one-list-of-names-and-an-underscore-is-only-a-habit.md)).
38. A script starts at `Developer.main()` ([0061](decisions/0061-a-script-starts-at-developer-main.md)).
39. `--header` writes `static` and `()` as scripts do ([0062](decisions/0062-the-header-writes-types-as-scripts-do.md)).
40. Quartz writes only `Nullable<Type>`; a script's `Type?` is still read ([0063](decisions/0063-a-nullable-type-is-written-nullable-and-the-short-form-is-only-read.md)).
41. A script declares template types, `Node<C>(content C)` ([0065](decisions/0065-a-script-declares-template-types.md)).
42. A type keeps `static` data, one value per type ([0066](decisions/0066-a-type-keeps-static-data.md)).
43. `Random.new(seed)` repeats its numbers; `shared()` is seeded by the system ([0069](decisions/0069-a-random-can-be-seeded.md)).
44. A refused call names the type and operation, `Number.clamp` ([0071](decisions/0071-a-refused-call-names-the-type-and-operation.md)).
45. Every part of a program is a layer, and all layers work alike: a layer holds named things and nothing else; a name it does not hold is looked for in the next layer ([0072](decisions/0072-every-part-of-a-program-is-a-layer-and-all-layers-work-alike.md)).
46. A type uses its own data and operations only through `this`: the type in a static operation, the value in any other ([0073](decisions/0073-a-type-uses-its-own-data-and-operations-only-through-this.md)).
47. A type cannot come from itself, directly or through other types ([0074](decisions/0074-a-type-cannot-come-from-itself.md)).
