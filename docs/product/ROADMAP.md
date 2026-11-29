# Roadmap

Updated 2026-11-30

## Next

- Files become modules that hold only types; operations move into types ([0013](decisions/0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md)).

## Later

- Private operations inside a type, next to today's public ones ([0013](decisions/0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md)).
- Interfaces or other kinds of type at file level ([0013](decisions/0013-each-level-of-a-program-holds-only-its-own-kind-of-thing.md)).
- Modules: `from "system" use { Console }` brings named parts of a library into a script (`.drafts/oop-bubble-sort.qrz`, proposed).
- Extension methods: add a method to an existing type, such as `array.bubble_sort()` (`.drafts/oop-bubble-sort.qrz`, proposed).
- User-defined groups of functions, such as `Developer { main() … }` (`.drafts/oop-bubble-sort.qrz`, proposed).
- Inline functions passed as values, such as `map((part) return part to Number)` (`.drafts/oop-bubble-sort.qrz`, proposed).
- Conversions written as `value to Type`, and an `Integer` type (`.drafts/oop-bubble-sort.qrz`, proposed).
