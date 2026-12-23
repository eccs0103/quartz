# Changelog

All notable changes to this product vision are documented in this file. The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## 2026-12-21

### Added

- [0065](decisions/0065-a-script-declares-template-types.md) A script declares template types
- [0066](decisions/0066-a-type-keeps-static-data.md) A type keeps static data
- [0067](decisions/0067-an-array-is-read-only-and-mutablearray-changes.md) An array is read-only, and `MutableArray` is the one that changes
- [0068](decisions/0068-quartz-ships-four-modules.md) Quartz ships four modules
- [0069](decisions/0069-a-random-can-be-seeded.md) A `Random` can be seeded
- [0070](decisions/0070-a-script-gets-its-arguments-and-talks-to-its-host.md) A script gets its arguments and talks to its host
- [0071](decisions/0071-a-refused-call-names-the-type-and-operation.md) A refused call names the type and operation
- Roadmap: recompiling built-in bodies for child types next; later `MutableArray` out of the core, sign-named operations through extensions, `export`, script-relative file paths, hashed `Set` and `Map`, per-argument messages, the core in Quartz, other hosts

### Changed

- [0040](decisions/0040-a-read-only-array-never-changes-size-and-an-array-of-any-length-is-built-on-its-type.md) superseded by [0067](decisions/0067-an-array-is-read-only-and-mutablearray-changes.md): `Array` is read-only, `MutableArray` changes
- [0054](decisions/0054-built-in-types-are-written-in-quartz-and-only-what-quartz-cannot-express-is-native.md) superseded by [0068](decisions/0068-quartz-ships-four-modules.md): the core stays native for now; libraries are written in Quartz; `;` is an empty body everywhere
- [0027](decisions/0027-quartz-is-called-like-an-operation-with-three-overloads.md) superseded by [0070](decisions/0070-a-script-gets-its-arguments-and-talks-to-its-host.md): `--path <path> [arguments…]`
- Rules 1, 9, 13, 14, 18, 20, 31, 35 and 40 reworded shorter; what they decide is unchanged

### Removed

- Roadmap: script types, `throw`, built-ins written in Quartz, a seeded `Random` and containers, now done or decided

## 2026-12-20

### Added

- [0064](decisions/0064-an-error-starts-with-its-type-and-message-then-lists-the-calls-from-the-throw-outward.md) An error starts with its type and message, then lists the calls from the throw outward

### Changed

- [0058](decisions/0058-an-error-names-the-line-to-fix-and-shows-the-way-it-came.md) superseded by [0064](decisions/0064-an-error-starts-with-its-type-and-message-then-lists-the-calls-from-the-throw-outward.md): type and message first, the line that threw at the top; the mark is named `@BlameCaller`

## 2026-12-19

### Added

- [0063](decisions/0063-a-nullable-type-is-written-nullable-and-the-short-form-is-only-read.md) A nullable type is written `Nullable<Type>`, and the short form is only read

### Changed

- Product and rules 3 and 9 now write `Nullable<Type>` ([0063](decisions/0063-a-nullable-type-is-written-nullable-and-the-short-form-is-only-read.md))

## 2026-12-17

### Added

- [0042](decisions/0042-quartz-keeps-the-smallest-structure-that-covers-the-whole-language.md) Quartz keeps the smallest structure that covers the whole language
- [0043](decisions/0043-a-colon-assigns-and-an-equals-sign-compares.md) A colon assigns and an equals sign compares
- [0044](decisions/0044-a-name-always-comes-before-its-type.md) A name always comes before its type
- [0045](decisions/0045-operations-and-data-are-written-in-snake-case-types-in-pascal-case.md) Operations and data are written in snake case, types in Pascal case
- [0046](decisions/0046-imports-and-deconstruction-share-one-form.md) Imports and deconstruction share one form
- [0047](decisions/0047-and-and-or-are-words-and-not-is-a-sign.md) And and or are words, and not is a sign
- [0048](decisions/0048-a-character-is-not-a-one-letter-text.md) A character is not a one-letter text
- [0049](decisions/0049-quartz-has-no-unions-and-a-nullable-value-may-point-nowhere.md) Quartz has no unions, and a nullable value may point nowhere
- [0050](decisions/0050-quartz-is-free-under-gpl-3-0-and-forks-of-the-interpreter-stay-open.md) Quartz is free under GPL-3.0, and forks of the interpreter stay open
- [0051](decisions/0051-types-are-strict-for-good-and-built-in-constants-cannot-be-overwritten.md) Types are strict for good, and built-in constants cannot be overwritten
- [0052](decisions/0052-a-value-of-a-type-is-made-only-through-the-types-own-builders.md) A value of a type is made only through the type's own builders
- [0053](decisions/0053-named-and-optional-arguments.md) Named and optional arguments (rejected)
- Roadmap: a script can fail on purpose, design open
- [0054](decisions/0054-built-in-types-are-written-in-quartz-and-only-what-quartz-cannot-express-is-native.md) Built-in types are written in Quartz, and only what Quartz cannot express is native
- [0055](decisions/0055-a-static-operation-is-marked-with-the-word-static.md) A static operation is marked with the word `static`
- [0056](decisions/0056-a-script-fails-on-purpose-by-throwing-an-error.md) A script fails on purpose by throwing an Error
- [0057](decisions/0057-every-type-can-be-extended-built-in-types-included.md) Every type can be extended, built-in types included
- [0058](decisions/0058-an-error-names-the-line-to-fix-and-shows-the-way-it-came.md) An error names the line to fix and shows the way it came
- [0059](decisions/0059-a-child-type-gives-its-parent-its-values-on-the-type-line.md) A child type gives its parent its values on the type line
- [0060](decisions/0060-a-type-has-one-list-of-names-and-an-underscore-is-only-a-habit.md) A type has one list of names, and an underscore is only a habit
- [0061](decisions/0061-a-script-starts-at-developer-main.md) A script starts at `Developer.main()`
- [0062](decisions/0062-the-header-writes-types-as-scripts-do.md) The header writes types as scripts do

### Changed

- [0028](decisions/0028-the-built-in-types-are-written-as-quartz-types.md) superseded by [0054](decisions/0054-built-in-types-are-written-in-quartz-and-only-what-quartz-cannot-express-is-native.md): bodies move into Quartz; only what Quartz cannot express stays native
- [0017](decisions/0017-null-is-a-type-and-nullable-is-the-only-union.md) superseded by [0049](decisions/0049-quartz-has-no-unions-and-a-nullable-value-may-point-nowhere.md): `Type?` is a value that may point nowhere, not a union
- [0001](decisions/0001-quartz-is-free-and-open-source-under-gpl-3-0.md) superseded by [0050](decisions/0050-quartz-is-free-under-gpl-3-0-and-forks-of-the-interpreter-stay-open.md): the reason for GPL-3.0 recorded
- [0005](decisions/0005-every-value-keeps-its-declared-type-and-built-in-constants-cannot-be-overwritten.md) superseded by [0051](decisions/0051-types-are-strict-for-good-and-built-in-constants-cannot-be-overwritten.md): the reason for strict types recorded

### Deprecated

- [0010](decisions/0010-one-file-per-platform-nothing-else-to-install.md) One file per platform, nothing else to install: the author's publishing method, not a product promise
- [0036](decisions/0036-built-in-types-and-their-overloads-follow-one-standard-order.md) Built-in types and their overloads follow one standard order: the author's ordering method, not a product promise

## 2026-12-11

### Added

- [0041](decisions/0041-the-header-only-describes-the-language-and-the-language-never-changes-to-serve-it.md) The header only describes the language, and the language never changes to serve it

## 2026-12-10

### Added

- [0040](decisions/0040-a-read-only-array-never-changes-size-and-an-array-of-any-length-is-built-on-its-type.md) A read-only array never changes size, and an array of any length is built on its type
- [0037](decisions/0037-an-array-has-no-plus-and-texts-and-arrays-share-a-read-only-array.md) An array has no `+`, and texts and arrays share a read-only array
- [0038](decisions/0038-built-in-names-are-full-words-and-an-operation-lives-on-the-value-it-acts-on.md) Built-in names are full words, and an operation lives on the value it acts on
- [0039](decisions/0039-a-random-is-a-value-and-random-shared-is-the-one-everyone-uses.md) A random is a value, and `Random.shared()` is the one everyone uses
- Roadmap: containers, a seeded `Random` through constructors, the static and `this` study
- Roadmap: sum, mean, minimum and maximum of arrays and sequences of numbers, once extension syntax exists (0038)
- Roadmap: a read-only array that texts and arrays both build on
- [0035](decisions/0035-texts-and-arrays-share-a-read-only-array.md) Texts and arrays share a read-only array
- [0036](decisions/0036-built-in-types-and-their-overloads-follow-one-standard-order.md) Built-in types and their overloads follow one standard order

### Changed

- [0037](decisions/0037-an-array-has-no-plus-and-texts-and-arrays-share-a-read-only-array.md) An array has no `+`, and texts and arrays share a read-only array: superseded by 0040
- [0024](decisions/0024-built-in-names-are-full-words-and-each-operation-lives-where-it-belongs.md) Built-in names are full words, and each operation lives where it belongs: superseded by 0038
- [0035](decisions/0035-texts-and-arrays-share-a-read-only-array.md) Texts and arrays share a read-only array: superseded by 0037
- [0021](decisions/0021-built-in-types-and-their-overloads-follow-one-standard-order.md) Built-in types and their overloads follow one standard order: superseded by 0036

### Removed

- Roadmap: the read-only array, now built (0035)

## 2026-12-07

### Added

- [0033](decisions/0033-a-type-takes-part-in-and-and-or-through-operations-named-and-and-or.md) A type takes part in and and or through operations named and and or
- [0034](decisions/0034-a-less-or-equal-b-is-a-less-b-or-a-equal-b.md) `a <= b` is `(a < b) or (a = b)`

### Changed

- [0030](decisions/0030-and-and-or-are-the-only-logic-operators.md) And and or are the only logic operators: superseded by 0033

## 2026-12-05

### Added

- [0032](decisions/0032-a-range-stops-before-its-end.md) A range stops before its end

## 2026-12-04

### Added

- [0031](decisions/0031-a-not-equal-b-is-not-a-equal-b-and-equality-cannot-be-overridden.md) `a != b` is `!(a = b)`, and equality cannot be overridden

## 2026-12-03

### Added

- [0022](decisions/0022-a-text-takes-data-in-braces.md) A text takes data in braces
- [0023](decisions/0023-a-text-or-a-character-knows-nine-escapes.md) A text or a character knows nine escapes
- [0024](decisions/0024-built-in-names-are-full-words-and-each-operation-lives-where-it-belongs.md) Built-in names are full words, and each operation lives where it belongs
- [0025](decisions/0025-nan-and-infinity-are-words-of-the-language-and-nan-equals-nan.md) Nan and infinity are words of the language, and nan equals nan
- [0026](decisions/0026-the-prompt-runs-a-whole-program-when-an-empty-line-ends-it.md) The prompt runs a whole program when an empty line ends it
- [0027](decisions/0027-quartz-is-called-like-an-operation-with-three-overloads.md) Quartz is called like an operation with three overloads
- [0028](decisions/0028-the-built-in-types-are-written-as-quartz-types.md) The built-in types are written as Quartz types
- [0029](decisions/0029-and-and-or-stop-early-and-a-type-takes-part-through-and-and-or-symbols.md) And and or stop early, and a type takes part in them through & and |

### Changed

- [0030](decisions/0030-and-and-or-are-the-only-logic-operators.md) supersedes [0029](decisions/0029-and-and-or-stop-early-and-a-type-takes-part-through-and-and-or-symbols.md): `&` and `|` are removed from the language; `and` and `or` are the only logic operators
- [0029](decisions/0029-and-and-or-stop-early-and-a-type-takes-part-through-and-and-or-symbols.md) is built for booleans: `and` and `or` stop when the answer is known; the roadmap keeps only how a script's own type takes part
- [0029](decisions/0029-and-and-or-stop-early-and-a-type-takes-part-through-and-and-or-symbols.md) supersedes [0018](decisions/0018-and-and-or-stop-when-the-answer-is-known.md): the words `and` and `or` stop early and are never overloaded directly; `&` and `|` run both sides and are the way a type takes part

- [0027](decisions/0027-quartz-is-called-like-an-operation-with-three-overloads.md) supersedes [0016](decisions/0016-quartz-runs-one-script-and-its-main.md): a script is run with `--path`, and a call that matches no overload is an error instead of opening the prompt. It also replaces the sentence of [0026](decisions/0026-the-prompt-runs-a-whole-program-when-an-empty-line-ends-it.md) about naming several scripts

## 2026-12-02

### Added

- [0020](decisions/0020-a-search-that-finds-nothing-gives-null.md) A search that finds nothing gives null
- [0021](decisions/0021-built-in-types-and-their-overloads-follow-one-standard-order.md) Built-in types and their overloads follow one standard order

## 2026-11-30

### Added

- [0001](decisions/0001-quartz-is-free-and-open-source-under-gpl-3-0.md) Quartz is free and open source under GPL-3.0
- [0002](decisions/0002-output-goes-through-a-print-keyword.md) Output goes through a print keyword (deprecated)
- [0003](decisions/0003-a-missing-value-counts-as-null-everywhere.md) A missing value counts as null everywhere (superseded by 0004)
- [0004](decisions/0004-null-exists-only-where-the-script-writes-or-declares-it.md) Null exists only where the script writes or declares it
- [0005](decisions/0005-every-value-keeps-its-declared-type-and-built-in-constants-cannot-be-overwritten.md) Every value keeps its declared type, and built-in constants cannot be overwritten
- [0006](decisions/0006-compound-assignment-operators.md) Compound assignment operators (deprecated)
- [0007](decisions/0007-every-error-says-where-in-the-script-it-happened.md) Every error says where in the script it happened
- [0008](decisions/0008-the-import-keyword.md) The import keyword (deprecated)
- [0009](decisions/0009-run-quartz-interactively-from-files-or-from-the-web.md) Run Quartz interactively, from files or from the web
- [0010](decisions/0010-one-file-per-platform-nothing-else-to-install.md) One file per platform, nothing else to install
- [0011](decisions/0011-before-1-0-a-release-may-break-old-scripts.md) Before 1.0, a release may break old scripts
- [0012](decisions/0012-functions-inside-functions.md) Functions inside functions (rejected)
- [0013](decisions/0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md) Each level of a program holds only its own kind of thing
- [0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md) A module holds only types and may open with imports
- [0015](decisions/0015-run-quartz-interactively-from-files-or-from-the-web-and-get-its-types-as-files.md) Run Quartz interactively, from files or from the web, and get its types as files
- [0016](decisions/0016-quartz-runs-one-script-and-its-main.md) Quartz runs one script and its main
- [0017](decisions/0017-null-is-a-type-and-nullable-is-the-only-union.md) Null is a type and Nullable is the only union
- [0018](decisions/0018-and-and-or-stop-when-the-answer-is-known.md) And and or stop when the answer is known (proposed)
- [0019](decisions/0019-a-text-or-a-character-ends-with-its-line.md) A text or a character ends with its line

### Changed

- [0016](decisions/0016-quartz-runs-one-script-and-its-main.md) supersedes [0015](decisions/0015-run-quartz-interactively-from-files-or-from-the-web-and-get-its-types-as-files.md): Quartz is given one script and runs its `main`, and other files join only by import, instead of every given script running. Anything but one script or `--header` opens the prompt
- The index of decisions is written without column padding, to stay inside its size budget; no decision changed
- [0015](decisions/0015-run-quartz-interactively-from-files-or-from-the-web-and-get-its-types-as-files.md) supersedes [0009](decisions/0009-run-quartz-interactively-from-files-or-from-the-web.md): `--header` writes the built-in types as one file per module instead of printing one list
- [0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md) supersedes [0013](decisions/0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md): import lines may open a module, the data of a type are always private, and the levels are named module, type, operation and data
- [0014](decisions/0014-a-module-holds-only-types-and-may-open-with-imports.md): wording corrected in place, at the owner's request. It says "module" where it said "library" and "data" where it said "datum"; the decision is unchanged
- [0013](decisions/0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md) supersedes [0012](decisions/0012-functions-inside-functions.md): the ban on functions inside functions is now part of a fixed three-level structure (file → types, type → operations and variables, operation → code)
