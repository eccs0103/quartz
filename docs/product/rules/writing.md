# Writing

## Gives

Every line of Quartz is spelled one way.

## Works

- The name comes first: `count Number : 0;`, `add(value Number) Number`, `for (index Number in …)`. Data that holds an operation then reads in the same order as the operation, `holder () Type` and `name() Type`.
- `:` assigns and `=` compares: `x : 3;` stores 3, `x = 3` gives `true` or `false`. Everyone learns `=` as equality at school, and `:` already gives a word its value in plain writing.
- Operations and data are `snake_case`: `to_string`, `square_root`. Types are `PascalCase`: `Number`, `MutableArray`. Prefixes such as `m_` are not used. camelCase hides every word after the first; these two read well at any length.
- Any name is allowed. The `_` in `_count` is a habit, not a rule.
- Names are taken from a module with `from "environment" use { Console };`.
- Later: `from X use { x, y, z }` takes names out of a value or a type.
- Everything Quartz shows (`--header`, error messages, built-in types, examples) writes `Nullable<Type>`. A script may still write `Type?`: Quartz reads it as `Nullable<Type>`, never refusing it and never suggesting it.
- Arguments are given in order, all of them, and a parameter has no default value: `Console.write(value: 3)` and `fill(count Number : 0)` are refused. An optional input is one more overload.

## Neighbours

- Operators: [Signs](signs.md).
- What a built-in operation is called: [Library](library.md).
