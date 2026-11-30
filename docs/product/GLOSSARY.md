# Glossary

| Term      | Meaning, in user words                                                                                  |
| --------- | ------------------------------------------------------------------------------------------------------- |
| Module    | A file. It opens with imports and holds types.                                                          |
| Type      | A part of a module that holds operations and private data.                                              |
| Operation | A part of a type that holds running code and its own data.                                              |
| Datum     | A named value, also called a variable. The plural is *data*.                                            |
| Import    | A line at the top of a module that names the library parts it uses.                                     |
| Workspace | The top level of a script: its functions, constants like `pi` and `e`, and built-ins like `write`.      |
| Template  | A type that takes other types, written with angle brackets, such as `Array<Number>`.                    |
| Nullable  | A type that may also hold `null`, written `Type?` or `Nullable<Type>`.                                  |
| Sequence  | A stream of values read one at a time, for example by `for … in`; `range(1, 11)` makes one.             |
