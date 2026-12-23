# Decisions

One record per product decision, in the [MADR 4.0](https://adr.github.io/madr/) format, numbered in the order they were made. A record is never deleted or rewritten: when a decision changes, a new record supersedes it.

| Number | Date | Decision | Status | Decided by |
| --- | --- | --- | --- | --- |
| [0001](0001-quartz-is-free-and-open-source-under-gpl-3-0.md) | 2023-08-30 | Quartz is free and open source under GPL-3.0 | superseded by [0050](0050-quartz-is-free-under-gpl-3-0-and-forks-of-the-interpreter-stay-open.md) | project author |
| [0002](0002-output-goes-through-a-print-keyword.md) | 2023-11-27 | Output goes through a print keyword | deprecated | project author |
| [0003](0003-a-missing-value-counts-as-null-everywhere.md) | 2023-11-28 | A missing value counts as null everywhere | superseded by [0004](0004-null-exists-only-where-the-script-writes-or-declares-it.md) | project author |
| [0004](0004-null-exists-only-where-the-script-writes-or-declares-it.md) | 2023-11-29 | Null exists only where the script writes or declares it | superseded by [0070](0070-a-script-gets-its-arguments-and-talks-to-its-host.md)023-11-29 | Null exists only where the script writes or declares it || project author |
| [0005](0005-every-value-keeps-its-declared-type-and-built-in-constants-cannot-be-overwritten.md) | 2023-11-29 | Every value keeps its declared type, and built-in constants cannot be overwritten | superseded by [0051](0051-types-are-strict-for-good-and-built-in-constants-cannot-be-overwritten.md) | project author |
| [0006](0006-compound-assignment-operators.md) | 2023-12-04 | Compound assignment operators | deprecated | project author |
| [0007](0007-every-error-says-where-in-the-script-it-happened.md) | 2024-08-03 | Every error says where in the script it happened | superseded by [0067](0067-an-array-is-read-only-and-mutablearray-changes.md)| project author |
| [0008](0008-the-import-keyword.md) | 2024-08-13 | The import keyword | deprecated | project author |
| [0009](0009-run-quartz-interactively-from-files-or-from-the-web.md) | 2024-08-13 | Run Quartz interactively, from files or from the web | superseded by [0015](0015-run-quartz-interactively-from-files-or-from-the-web-and-get-its-types-as-files.md) | project author |
| [0010](0010-one-file-per-platform-nothing-else-to-install.md) | 2025-09-24 | One file per platform, nothing else to install | deprecated | project author |
| [0011](0011-before-1-0-a-release-may-break-old-scripts.md) | 2026-03-07 | Before 1.0, a release may break old scripts | superseded by [0068](0068-quartz-ships-four-modules.md)| project author |
| [0012](0012-functions-inside-functions.md) | 2026-11-30 | Functions inside functions | superseded by [0013](0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md) | project author |
| [0013](0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md) | 2026-11-30 | Each level of a program holds only its own kind of thing | superseded by [0014](0014-a-module-holds-only-types-and-may-open-with-imports.md) | project author |
| [0014](0014-a-module-holds-only-types-and-may-open-with-imports.md) | 2026-11-30 | A module holds only types and may open with imports | accepted | project author |
| [0015](0015-run-quartz-interactively-from-files-or-from-the-web-and-get-its-types-as-files.md) | 2026-11-30 | Run Quartz interactively, from files or from the web, and get its types as files | superseded by [0016](0016-quartz-runs-one-script-and-its-main.md) | project author |
| [0016](0016-quartz-runs-one-script-and-its-main.md) | 2026-11-30 | Quartz runs one script and its main | superseded by [0027](0027-quartz-is-called-like-an-operation-with-three-overloads.md) | project author |
| [0017](0017-null-is-a-type-and-nullable-is-the-only-union.md) | 2026-11-30 | Null is a type and Nullable is the only union | superseded by [0049](0049-quartz-has-no-unions-and-a-nullable-value-may-point-nowhere.md) | project author |
| [0018](0018-and-and-or-stop-when-the-answer-is-known.md) | 2026-11-30 | And and or stop when the answer is known | superseded by [0029](0029-and-and-or-stop-early-and-a-type-takes-part-through-and-and-or-symbols.md) | project author |
| [0019](0019-a-text-or-a-character-ends-with-its-line.md) | 2026-11-30 | A text or a character ends with its line | accepted | project author |
| [0020](0020-a-search-that-finds-nothing-gives-null.md) | 2026-12-02 | A search that finds nothing gives null | accepted | project author |
| [0021](0021-built-in-types-and-their-overloads-follow-one-standard-order.md) | 2026-12-02 | Built-in types and their overloads follow one standard order | superseded by [0036](0036-built-in-types-and-their-overloads-follow-one-standard-order.md) | project author |
| [0022](0022-a-text-takes-data-in-braces.md) | 2026-12-03 | A text takes data in braces | accepted | project author |
| [0023](0023-a-text-or-a-character-knows-nine-escapes.md) | 2026-12-03 | A text or a character knows nine escapes | accepted | project author |
| [0024](0024-built-in-names-are-full-words-and-each-operation-lives-where-it-belongs.md) | 2026-12-03 | Built-in names are full words, and each operation lives where it belongs | superseded by [0038](0038-built-in-names-are-full-words-and-an-operation-lives-on-the-value-it-acts-on.md) | project author |
| [0025](0025-nan-and-infinity-are-words-of-the-language-and-nan-equals-nan.md) | 2026-12-03 | Nan and infinity are words of the language, and nan equals nan | accepted | project author |
| [0026](0026-the-prompt-runs-a-whole-program-when-an-empty-line-ends-it.md) | 2026-12-03 | The prompt runs a whole program when an empty line ends it | accepted | project author |
| [0027](0027-quartz-is-called-like-an-operation-with-three-overloads.md) | 2026-12-03 | Quartz is called like an operation with three overloads | superseded by [0070](0070-a-script-gets-its-arguments-and-talks-to-its-host.md) | project author |
| [0028](0028-the-built-in-types-are-written-as-quartz-types.md) | 2026-12-03 | The built-in types are written as Quartz types | superseded by [0054](0054-built-in-types-are-written-in-quartz-and-only-what-quartz-cannot-express-is-native.md) | project author |
| [0029](0029-and-and-or-stop-early-and-a-type-takes-part-through-and-and-or-symbols.md) | 2026-12-03 | And and or stop early, and a type takes part in them through & and \| | superseded by [0030](0030-and-and-or-are-the-only-logic-operators.md) | project author |
| [0030](0030-and-and-or-are-the-only-logic-operators.md) | 2026-12-03 | And and or are the only logic operators | superseded by [0033](0033-a-type-takes-part-in-and-and-or-through-operations-named-and-and-or.md) | project author |
| [0031](0031-a-not-equal-b-is-not-a-equal-b-and-equality-cannot-be-overridden.md) | 2026-12-04 | `a != b` is `!(a = b)`, and equality cannot be overridden | accepted | project author |
| [0032](0032-a-range-stops-before-its-end.md) | 2026-12-05 | A range stops before its end | accepted | project author |
| [0033](0033-a-type-takes-part-in-and-and-or-through-operations-named-and-and-or.md) | 2026-12-07 | A type takes part in and and or through operations named and and or | accepted | project author |
| [0034](0034-a-less-or-equal-b-is-a-less-b-or-a-equal-b.md) | 2026-12-07 | `a <= b` is `(a < b) or (a = b)` | accepted | project author |
| [0035](0035-texts-and-arrays-share-a-read-only-array.md) | 2026-12-10 | Texts and arrays share a read-only array | superseded by [0037](0037-an-array-has-no-plus-and-texts-and-arrays-share-a-read-only-array.md) | project author |
| [0036](0036-built-in-types-and-their-overloads-follow-one-standard-order.md) | 2026-12-10 | Built-in types and their overloads follow one standard order | deprecated | project author |
| [0037](0037-an-array-has-no-plus-and-texts-and-arrays-share-a-read-only-array.md) | 2026-12-10 | An array has no `+`, and texts and arrays share a read-only array | superseded by [0040](0040-a-read-only-array-never-changes-size-and-an-array-of-any-length-is-built-on-its-type.md) | project author |
| [0038](0038-built-in-names-are-full-words-and-an-operation-lives-on-the-value-it-acts-on.md) | 2026-12-10 | Built-in names are full words, and an operation lives on the value it acts on | accepted | project author |
| [0039](0039-a-random-is-a-value-and-random-shared-is-the-one-everyone-uses.md) | 2026-12-10 | A random is a value, and `Random.shared()` is the one everyone uses | accepted | project author |
| [0040](0040-a-read-only-array-never-changes-size-and-an-array-of-any-length-is-built-on-its-type.md) | 2026-12-10 | A read-only array never changes size, and an array of any length is built on its type | superseded by [0067](0067-an-array-is-read-only-and-mutablearray-changes.md) | project author |
| [0041](0041-the-header-only-describes-the-language-and-the-language-never-changes-to-serve-it.md) | 2026-12-11 | The header only describes the language, and the language never changes to serve it | accepted | project author |
| [0042](0042-quartz-keeps-the-smallest-structure-that-covers-the-whole-language.md) | 2026-12-17 | Quartz keeps the smallest structure that covers the whole language | accepted | project author |
| [0043](0043-a-colon-assigns-and-an-equals-sign-compares.md) | 2026-12-17 | A colon assigns and an equals sign compares | accepted | project author |
| [0044](0044-a-name-always-comes-before-its-type.md) | 2026-12-17 | A name always comes before its type | accepted | project author |
| [0045](0045-operations-and-data-are-written-in-snake-case-types-in-pascal-case.md) | 2026-12-17 | Operations and data are written in snake case, types in Pascal case | accepted | project author |
| [0046](0046-imports-and-deconstruction-share-one-form.md) | 2026-12-17 | Imports and deconstruction share one form | accepted | project author |
| [0047](0047-and-and-or-are-words-and-not-is-a-sign.md) | 2026-12-17 | And and or are words, and not is a sign | accepted | project author |
| [0048](0048-a-character-is-not-a-one-letter-text.md) | 2026-12-17 | A character is not a one-letter text | accepted | project author |
| [0049](0049-quartz-has-no-unions-and-a-nullable-value-may-point-nowhere.md) | 2026-12-17 | Quartz has no unions, and a nullable value may point nowhere | accepted | project author |
| [0050](0050-quartz-is-free-under-gpl-3-0-and-forks-of-the-interpreter-stay-open.md) | 2026-12-17 | Quartz is free under GPL-3.0, and forks of the interpreter stay open | accepted | project author |
| [0051](0051-types-are-strict-for-good-and-built-in-constants-cannot-be-overwritten.md) | 2026-12-17 | Types are strict for good, and built-in constants cannot be overwritten | accepted | project author |
| [0052](0052-a-value-of-a-type-is-made-only-through-the-types-own-builders.md) | 2026-12-17 | A value of a type is made only through the type's own builders | accepted | project author |
| [0053](0053-named-and-optional-arguments.md) | 2026-12-17 | Named and optional arguments | rejected | project author |
| [0054](0054-built-in-types-are-written-in-quartz-and-only-what-quartz-cannot-express-is-native.md) | 2026-12-17 | Built-in types are written in Quartz, and only what Quartz cannot express is native | superseded by [0068](0068-quartz-ships-four-modules.md) | project author |
| [0055](0055-a-static-operation-is-marked-with-the-word-static.md) | 2026-12-17 | A static operation is marked with the word `static` | accepted | project author |
| [0056](0056-a-script-fails-on-purpose-by-throwing-an-error.md) | 2026-12-17 | A script fails on purpose by throwing an Error | accepted | project author |
| [0057](0057-every-type-can-be-extended-built-in-types-included.md) | 2026-12-17 | Every type can be extended, built-in types included | accepted | project author |
| [0058](0058-an-error-names-the-line-to-fix-and-shows-the-way-it-came.md) | 2026-12-17 | An error names the line to fix and shows the way it came | superseded by [0064](0064-an-error-starts-with-its-type-and-message-then-lists-the-calls-from-the-throw-outward.md) | project author |
| [0059](0059-a-child-type-gives-its-parent-its-values-on-the-type-line.md) | 2026-12-17 | A child type gives its parent its values on the type line | accepted | project author |
| [0060](0060-a-type-has-one-list-of-names-and-an-underscore-is-only-a-habit.md) | 2026-12-17 | A type has one list of names, and an underscore is only a habit | accepted | project author |
| [0061](0061-a-script-starts-at-developer-main.md) | 2026-12-17 | A script starts at `Developer.main()` | accepted | project author |
| [0062](0062-the-header-writes-types-as-scripts-do.md) | 2026-12-17 | The header writes types as scripts do | accepted | project author |
| [0063](0063-a-nullable-type-is-written-nullable-and-the-short-form-is-only-read.md) | 2026-12-19 | A nullable type is written `Nullable<Type>`, and the short form is only read | accepted | project author |
| [0064](0064-an-error-starts-with-its-type-and-message-then-lists-the-calls-from-the-throw-outward.md) | 2026-12-20 | An error starts with its type and message, then lists the calls from the throw outward | accepted | project author |
| [0065](0065-a-script-declares-template-types.md) | 2026-12-21 | A script declares template types | accepted | project author |
| [0066](0066-a-type-keeps-static-data.md) | 2026-12-21 | A type keeps static data | accepted | project author |
| [0067](0067-an-array-is-read-only-and-mutablearray-changes.md) | 2026-12-21 | An array is read-only, and `MutableArray` is the one that changes | accepted | project author |
| [0068](0068-quartz-ships-four-modules.md) | 2026-12-21 | Quartz ships four modules | accepted | project author |
| [0069](0069-a-random-can-be-seeded.md) | 2026-12-21 | A `Random` can be seeded | accepted | project author |
| [0070](0070-a-script-gets-its-arguments-and-talks-to-its-host.md) | 2026-12-21 | A script gets its arguments and talks to its host | accepted | project author |
| [0071](0071-a-refused-call-names-the-type-and-operation.md) | 2026-12-21 | A refused call names the type and operation | accepted | project author |
