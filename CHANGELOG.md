## 0.10.0 (01.01.2027)
- Added types written in scripts: `Counter(count Number) { … }` holds private data and operations. Its values are made by its own builders, such as `static start(count Number) Counter return this(count);`.
- Added `this`: the value inside an operation, the type inside a `static` one. A type reaches its own data and operations only through it, such as `this._count`.
- Added child types: `BigCounter(size Number) from Counter(size * 10) { … }`. Any type can be a parent, `Number` and `String` included, and a child can replace its operations.
- Added template types, such as `Node<C>(content C) { … }`, used as `Node<Number>`.
- Added `throw` and the built-in type `Error`: `throw Error.new("Negative");` stops the script with that message. Nothing catches an error yet.
- Added the `containers` module, with collections that grow: `List`, `Set`, `Map`, `Stack`, `Queue` and `Pair`.
- Added to the console's module, now `environment`: `File` (`read`, `write`), `Clock.now()`, `Process` (`arguments`, `exit`) and `Entropy.seed()`.
- Added script arguments: `quartz --path script.qrz a b` gives `[a, b]` in `Process.arguments()`.
- Added `Random.new(seed)`, which gives the same numbers every run.
- Added `hash()` on every value: a number that is the same for equal values while a script runs.
- An error now shows its type and message, then every call that led to it with its script, line and column, starting where it happened.
- A refused call now names the type and lists only the arguments: `No overload for 'Number.clamp' matches arguments (String, Number)`.
- A wrong result is now reported at its `return` instead of at the call.
- Writing an element, such as `list()[index()] : value()`, now runs left to right. Previously `value()` ran first.
- Fixed `\0` followed by digits: `"\012"` is now three characters. Previously it was one.
- Long-running scripts are faster: bubble sort of 1,000 numbers takes about 0.4 seconds instead of 2.2, and a loop of 1,000,000 steps about 0.3 instead of 0.9.
- `--header` now writes four files, one per module, and shows types as scripts write them, with `static`, parentheses and `Nullable<Type>`. `Type?` still works in scripts.
- **Breaking:** A script now starts at `Developer.main()`. Put `main` and your other operations into `Developer() { … }`, mark them `static`, and call them through `this`, such as `this.add(2, 3)`.
- **Breaking:** Data can no longer stand outside a type. Move it into a type as `static` data, such as `static _count Number : 0;`.
- **Breaking:** The `system` module is gone. Import `Console` from `"environment"` and `Random` from `"generators"`.
- **Breaking:** An `Array`, such as `[1, 2, 3]`, can no longer be changed. Use `MutableArray<Number>.copy([1, 2, 3])` to write, `sort`, `reverse`, `fill` or `swap`, and `MutableArray<Number>.filled(3, 0)` instead of `Array<Number>.filled(3, 0)`.
- **Breaking:** Removed `ImmutableArray`. Write `Array` instead.
- **Breaking:** The body of an operation is now a block. Write `{ Console.write(1); }` instead of a bare `Console.write(1);`. Only a single `return` may stand without braces, meant for getters, setters and builders, such as `count() Number return this._count;`.
- **Breaking:** A lone `;` is refused. Remove it, or write `{ }` for an empty body.
- **Breaking:** `static`, `this` and `throw` are now keywords. Rename any data, parameters or operations with these names.

## 0.9.0 (15.12.2026)
- Added data inside texts: `"Hello {name}, you are {age}"` writes each value in braces as text, any expression included, such as `{age + 1}` or `{String.join(", ", numbers)}`. Empty braces `{}` add nothing.
- Added `nan` and `infinity` as words of the language. `nan = nan` is `true`, so `value = nan` checks for not-a-number; `-infinity` is written with a minus.
- Added `Random` to the `system` module. A `Random` is a value: `Random.shared()` gives the one everyone uses, and its operations are `boolean`, `number`, `integer`, `character`, `range`, `item` and `shuffle`, such as `Random.shared().integer(1, 6)`. `range` gives a `Sequence<Number>`, like `Iterator.range`.
- Added operations called on a number: `absolute`, `sign`, `floor`, `ceiling`, `round`, `truncate`, `snap`, `square_root`, `cube_root`, `power`, `exponential`, `logarithm`, trigonometry (`sine` … `arctangent`, `hyperbolic_sine`, `hyperbolic_cosine`, `hyperbolic_tangent`), `to_degrees`, `to_radians`, `minimum`, `maximum`, `clamp`, `wrap`, `interpolate`, `ratio`, `rescale`, `is_integer`, `is_finite`, `to_character` and `to_string(digits)`, such as `16.square_root()`, `3.minimum(7)` and `2.square_root().to_string(3)`.
- Added constants on `Number`: `Number.pi()`, `Number.e()`, `Number.tau()`, `Number.maximum_value()`, `Number.minimum_value()` and `Number.epsilon()`.
- Added to `Character`: `+` and `-` with a number, `+` with a character, `-` between characters, `is_digit`, `is_letter`, `is_letter_or_digit`, `is_whitespace`, `is_upper`, `is_lower`, `to_upper`, `to_lower`, `repeat`, `minimum`, `maximum` and `clamp`.
- Added to `String`: comparison with `<`, `<=`, `>`, `>=`, `is_empty`, `is_whitespace`, `to_upper`, `to_lower`, `trim`, `trim_start`, `trim_end`, `contains`, `starts_with`, `ends_with`, `index_of`, `last_index_of`, `slice`, `replace`, `repeat`, `pad_start`, `pad_end`, `split` and `to_number`.
- Added `String.empty()`, `String.new_line()` and `String.join(separator, values)`, such as `String.join("-", [1, 2])`.
- Added `ImmutableArray<Type>`, an array that can only be read: index, `length`, `contains`, `index_of`, `last_index_of`, `slice` and `for … in`. Texts and arrays are both read-only arrays, so these operations work on both, such as `"abc".contains('b')`.
- Added to `Array`: `reverse`, `sort`, `fill` and `swap`, and `Array<Type>.filled(length, value)`, which builds an array of any length, such as `Array<Number>.filled(3, 0)`.
- Added `Iterator.range` with characters and with a step, such as `Iterator.range('a', 'z', 2)`.
- Added `Console.read()` without a message and `Console.write()` without a value.
- A search that finds nothing, such as `index_of`, gives `null`.
- `and` and `or` now stop when the answer is known: `false and fail()` never runs `fail`.
- `a != b` now always means `!(a = b)`, and `a <= b` means `(a < b) or (a = b)` (`>=` likewise), so they never disagree with `=`, `<` and `>`. `--header` no longer lists `[!=]`, `[<=]` and `[>=]`, and a refused comparison such as `3 <= true` names `[<]`.
- The prompt now collects lines until an empty line, then runs them as one program and its `main`. Each program starts with nothing declared.
- A script that cannot be read is reported once, with the reason. Quartz exits with code `1` when a script cannot be read or stops with an error.
- Quartz now reads and writes the console in UTF-8, so a text such as `"Ω ж ✓"` shows as written instead of `?`.
- `--header` now names every parameter, such as `[+](other Number)`, instead of `arg_1`, and lists the types and every overload in one fixed order: simple types first, fewer arguments first.
- [Grammar](./grammar.ebnf) now matches the parser rule for rule: it adds `%`, the `;` after `return`, escapes in texts and characters, data in braces, keywords, comments and whitespace.
- Deep recursion now stops with "Call stack is too deep" and its line and column. Previously Quartz crashed with a stack overflow.
- More mistakes are now reported with their line and column instead of running on: reading past the end of the input ("No input left to read"), a result too big for memory, `current()` before `next()` on a sequence, and a fractional index such as `array[0.5]` (previously it read `array[0]`).
- An unknown type in a parameter or a result, such as `f(x Foo)`, is now refused where it is written. Previously it was accepted.
- Two parameters with the same name, such as `f(x Number, x Number)`, are now refused.
- `for (x Type in …)` now checks every element against `Type`: `for (x String in [1, 2])` is refused. Previously it ran.
- An extra token inside brackets, such as the `2` in `(1 2)` or `f(1 2)`, is now reported where it stands, and a missing name is reported at the token that stands in its place instead of at the start of the block.
- Fixed a type such as `Array<Number]` being accepted without its closing `>`; it is now refused at the wrong bracket.
- Operations run faster: finding the right overload no longer searches every enclosing scope, and deep recursion no longer slows down each type check. Parsing a script now takes about 20% less time, and running it up to 17% less.
- **Breaking:** A script is run with `quartz --path script.qrz` (a file or a web address) instead of `quartz script.qrz`. Any call other than `quartz`, `quartz --path <path>` and `quartz --header` lists these three and exits with code `1`. Previously several paths ran one after another, and a wrong call opened the prompt.
- **Breaking:** The prompt no longer runs each line on its own. End a program with an empty line.
- **Breaking:** Removed `Math` from the `system` module. Write `Number.pi()` instead of `Math.pi()` and `Number.e()` instead of `Math.e()`, and remove `Math` from `from "system" use { … }`.
- **Breaking:** `Iterator` is now built in and no longer part of the `system` module. Remove it from `from "system" use { … }`.
- **Breaking:** Removed `&` and `|`. Write `and` and `or` instead. A type takes part in `and` and `or` through its operations `[and]` and `[or]`, and `&` is now refused as an unexpected character.
- **Breaking:** `and`, `or`, `nan` and `infinity` are now keywords. Rename any data, parameters or operations with these names.
- **Breaking:** A text is now an `ImmutableArray<Character>` instead of an `Array<Character>`. An operation that takes an `Array<Character>` no longer accepts a text: declare its parameter as `ImmutableArray<Character>`. Changing a character of a text, such as `text[0] : 'x'`, is refused like any missing operation.
- **Breaking:** A type can no longer be called like an operation: `Number(5)` is refused. Write the value itself.
- **Breaking:** A `{` inside a text now starts data. Write `\{` for a real brace.
- **Breaking:** A text or a character knows only the escapes `\n`, `\t`, `\r`, `\0`, `\\`, `\"`, `\'`, `\{` and `\}`. Any other `\`, such as `\q` or `\u0041`, is refused with its line and column. Previously `\q` stopped Quartz without a position, and `\u0041` wrote `A`.
- **Breaking:** Names, numbers and the space between them use only the characters the [grammar](./grammar.ebnf) lists. A name such as `café`, a digit such as `١` or a non-breaking space is refused with its line and column. Previously `café` ran, and `١٢` stopped Quartz without a position.
- **Breaking:** An operation no longer sees the data of the operation that called it. Pass the value as an argument instead.

## 0.8.1 (02.12.2026)
- Names can now start with `_`, such as `_value`.
- Starting Quartz with more than one argument now opens the interactive prompt. Previously it stopped with an unhandled error.
- **Breaking:** `--header` now writes one file per module into the current folder, `global.header.qrz` and `system.header.qrz`, and prints their paths. It replaces files with these names. Read the files instead of the printed output.
- **Breaking:** A text or a character now ends with its line. Write `\n` instead of a line break inside the quotes.

## 0.8.0 (30.11.2026)
- Added imports: `from "system" use { Console, Iterator, Math };` at the top of a script names the types it uses.
- Added `system` module with the types `Console` (`read`, `write`), `Iterator` (`range`) and `Math` (`pi`, `e`).
- Types can now have operations called on the type itself, such as `Console.write("Hello")`.
- `--header` output now lists `Console`, `Iterator` and `Math` in place of `@Workspace`.
- **Breaking:** Removed the built-in `read(message)` and `write(value)`. Import `Console` and use `Console.read(message)` and `Console.write(value)` instead.
- **Breaking:** Removed the built-in `range(max)` and `range(min, max)`. Import `Iterator` and use `Iterator.range(...)` instead.
- **Breaking:** Removed the built-in constants `pi` and `e`. Import `Math` and use `Math.pi()` and `Math.e()` instead.
- **Breaking:** `from` and `use` are now keywords. Rename any data, parameters or operations with these names.

## 0.7.2 (30.11.2026)
- Fixed operation calls evaluating their arguments more than once: each argument now runs exactly once.
- Improved execution speed, most of all for operation calls, `break` and `continue`.
- **Breaking:** `break` and `continue` inside an operation no longer affect a loop in its caller and now report an error. Return a `Boolean` and test it in the caller's loop instead.

## 0.7.1 (06.05.2026)
- Added modulo operator `%` for `Number`. Operator precedence is equal to `*` and `/`.
- Function bodies now accept any single statement, not just a block `{ ... }`. Braces remain optional for multi-statement bodies.
- Fixed inheritance type-checking: a value of a derived type is now correctly accepted wherever its base type is expected. Previously the check was a stub and always returned `false` for class hierarchies.
- Improved duplicate-declaration error: the message now includes the full overload signature (name + parameter types), making it easier to identify which overload conflicts.
- Operator methods in the type header (`--header` output) are now shown in bracket notation — `[+]`, `[-]`, `[*]`, `[/]`, `[%]`, `[<]`, `[<=]`, `[>]`, `[>=]`, `[=]`, `[!=]`, `[!]`, `[&]`, `[|]`, `[...]` — to visually distinguish operators from regular named methods.

## 0.7.0 (07.03.2026)
- First-Class Functions: Full support for function declarations, parameters, and `return` semantics.
- Arrays & Sequences: Added array literals and indexer access.
- Advanced Control Flow: Implemented standard `break`, `continue`, and `return` behavior across all scopes.
- Enhanced Templates: Improved handling of generic types and more robust nullable type unwrapping.
- Stricter Validation: Refined overload resolution and stricter argument compatibility checks.
- Improved Error Reporting: Added specific diagnostics for common runtime issues, including `OutOfRange` errors for collections.
- Refined Runtime: Significant performance and stability optimizations for the core execution engine.

## 0.6.1 (22.02.2026)
- Reduced memory allocations during evaluation of logical and comparison operations.
- Fixed a lexer bug: error messages now correctly report the unexpected character at the cursor position.
- Improved formatting and increased stability of the runtime type-system output produced by the `--header` CLI flag.
- Enhanced documentation (`README.md`) with many new, detailed code examples.

## 0.6.0 (19.02.2026)
- Added `Character` type with single-quote literal syntax (e.g., `'a'`). Supports `to_string()`, `to_number()`, comparison operators, and concatenation with `String`.
- Introduced dot-notation for member access and method calls: `value.method()`, `value.field`.
- Enabled `for` loops with typed iteration variables: `for (item Type in collection) { ... }`.
- Added generic `Sequence<T>` type with `next()` and `current()` operations for sequential iteration.
- Added `range(max)` and `range(min, max)` workspace functions that produce `Sequence<Number>`.
- Added `@Workspace` type representing the module-level scope; workspace operations dispatch without a `this` parameter.
- Added `--header` CLI flag to print the full runtime type system.
- Added single-line comment support (`//`).
- Optimized the lexer: switched from `^`-anchored regex with O(n²) string mutation to `\G`-anchored matching over a cursor, making tokenization linear.
- Optimized the parser: replaced `JsonSerializer` string deserialization and `Convert.ToDouble` with lightweight `Regex.Unescape` and `double.Parse`.
- Improved error messages and exception categorization.

## 0.5.0 (13.02.2026)
- Added `while` loops with support for `break` and `continue` statements.
- Introduced generic types system with `Template` support (e.g., `Nullable<Number>`, `Nullable<String>`).
- Added syntactic sugar for optional types: `Type?` is equivalent to `Nullable<Type>`.
- Implemented polymorphic `Any` type that can hold values of any type.
- Added logical operators: `&` (AND), `|` (OR), `!` (NOT).
- Added comparison operators: `!=` (not equal), `=` (equal), `<`, `>`, `<=`, `>=`.
- Introduced `String` type with concatenation support via `+` operator.
- Implemented `read(message)` function for user input.
- Established type hierarchy with `Any` as the base type for all other types.
- Improved error messages with better context and range information.
- Added `to_string` operation for all types for string conversion.

## 0.4.3 (17.11.2025)
- Semicolons (`;`) at the end of blocks are now optional.
- Allowed the use of extra (superfluous) semicolons.
- Added support for single-statement blocks without braces (`{`, `}`).

## 0.4.2 (14.11.2025)
- Improved OOP structure.
- Added the ability to add primitive blocks.
- Improved the assignment system.
- Added `Null` type.

## 0.4.0 (14.11.2025)
- Added scopes.
- Added `if`, `else` operators and their operation with `Boolean` data.
- Added comparison operators `=`, `<`, `<=`, `>`, `>=` for `Number` data.
- Improved and updated the language grammar. Improved variable declarations.
- Added a simplified OOP system.

## 0.3.0 (24.09.2025)
- Introduced strict typing and operators working with them into the core.
- Improved error descriptions and ranges.
- Strictly defined grammar.
- Fixed numerous minor bugs.

## 0.1.16 (13.08.2024)
- Added strings and the `import` keyword. Currently, strings are used only to specify the path after the `import` keyword. The `import` keyword allows you to execute code from a file at the specified path using the **current** interpreter.
- Added the ability to specify paths as interpreter launch arguments, thereby importing other scripts immediately upon execution.

## 0.1.15 (03.08.2024)
- Added the future to call functions. Currently, there is only the `Write(...Values)` function instead of the `print` keyword.
- Optimized code execution in the following areas:
  - token parsing,
  - keyword recognition,
  - token sequence traversal,
  - creation of regions in brackets,
  - tree parsing for various operations,
  - evaluation of the tree from different nodes.
- Fixed token position detection.
- Any error now includes its position.
- Fixed parsing errors with multiple brackets.

## 0.1.12 (10.02.2024)
- Temporarily removed unstable operators `+:`, `-:`, `*:`, `/:`.
- Interpreter split into parts for easier management. Code simplified using patterns.
- Parser structure changed. Pointer tracking during code reading implemented. Parser errors now indicate error location.
- Keyword `print` now requires parentheses.

## 0.1.10 (04.12.2023)
- Added operators `+:`, `-:`, `*:`, `/:`.
- Optimized token parsing.

## 0.1.9 (29.11.2023)
- Added the keyword `null`. To use a missing value, it's necessary to explicitly use `null`. The absence of a value is no longer automatically considered as `null`.
- Improved recognition of semicolons.
- Now the initial variables `E` and `Pi` are considered non-writable. Their values cannot be changed.
- Improved adaptability and interpretation of variables.
- Fixed a bug where it was possible to initialize a variable with itself.


## 0.1.7 (28.11.2023)
- Now you can execute code with multiple instructions.
- Added the ability to work with signed numbers. For example: `+2`, `-4`.
- Improved language adaptability. Now, the absence of a value anywhere will be interpreted as `null`;
- Changed syntax. Now it's mandatory to put a semicolon after each instruction.

## 0.1.5 (27.11.2023)
- Optimized parsing of code in brackets.
- Improved error descriptions.
- Added the ability to put a semicolon at the end of a line. It can also be omitted.
- Added the ability to declare variables, initialize them, and change their values.
- Now, only data in the `print()` key block will be output to the console.

## Release 0.1.2 (24.11.2023)
First stable version
