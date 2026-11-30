# Glossary

## The four words

Text about Quartz uses only these four. *Same* may be swapped for the term. *A kind of it* goes one way: every getter is an operation, but not every operation is a getter.

| Term      | Meaning, in user words                                     | Same                                                             | A kind of it                                                                                                                                                                                                                                  |
| --------- | ---------------------------------------------------------- | ---------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Module    | A file. It opens with imports and holds types.             | library, namespace, file, source file, script, unit, package     | standard library, entry module, workspace                                                                                                                                                                                                     |
| Type      | A part of a module that holds operations and private data. | datatype                                                         | class, interface, structure, struct, record, enum, union, trait, protocol, mixin, abstract class, static class, template (generic type), primitive, alias type, group                                                                         |
| Operation | A part of a type that holds running code and its own data. | function, method, procedure, routine, subroutine, member function | getter, setter, constructor, destructor, operator (`+`, `[]`, `[...]`), indexer, accessor, conversion, extension method, lambda, inline function, callback, event handler, generator, overload, native function, `main`                        |
| Data      | One or many named values.                                  | datum, variable, field, member variable, state                   | constant, property (see below), parameter, argument, local, loop variable, static field, global, enum member                                                                                                                                  |

## Words that look like aliases

| Word                    | Why it is not one                                                                                                                |
| ----------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| property                | Two meanings. A stored one is data. One with a getter or setter is an operation used like data. Context decides.                 |
| value                   | What data holds: `5` is a value, `count Number : 5` is data.                                                                     |
| object, instance        | A value of a type, not a type.                                                                                                   |
| member                  | Either an operation or data of a type.                                                                                           |
| scope                   | Where names are visible. A module, a type and an operation each have one.                                                        |
| attribute               | In `@Getter`, a mark on an operation. In other languages, a word for data.                                                       |
| delegate, function type | A type whose values are operations.                                                                                              |
| package                 | Counted as the same as a module, but in some languages it means many modules.                                                    |

## Other terms

| Term      | Meaning, in user words                                                                                    |
| --------- | --------------------------------------------------------------------------------------------------------- |
| Import    | A line at the top of a module that names the types it uses from other modules.                            |
| Workspace | The top level of a script: its operations, its data and the types it imported.                            |
| Template  | A type that takes other types, written with angle brackets, such as `Array<Number>`.                      |
| Null      | The type that holds only `null`.                                                                          |
| Nullable  | The union of a type and `Null`, written `Type?` or `Nullable<Type>`. The only union.                      |
| Sequence  | A stream of values read one at a time, for example by `for … in`; `Iterator.range(1, 11)` makes one.      |
