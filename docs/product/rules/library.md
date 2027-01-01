# Library

## Gives

What comes with Quartz is found where you expect it, under its full name.

## Works

- The core module needs no import; the others are imported.

| Module        | Holds                                                                        | Written in            |
| ------------- | ---------------------------------------------------------------------------- | --------------------- |
| (core)        | numbers, texts, characters, booleans, arrays, sequences, `Iterator`, `Error` | the interpreter       |
| `environment` | `Console`, `Clock`, `File`, `Process`, `Entropy`: what the host gives        | the interpreter       |
| `generators`  | `Random`                                                                     | Quartz, like a script |
| `containers`  | `Pair`, `List`, `Set`, `Map`, `Stack`, `Queue`                               | Quartz, like a script |

- `environment` is the contract with the host: another host gives the same names with its own insides, and the libraries do not change.
- There is no `LinkedList`.
- A library written in Quartz is slower than one built in, about 2.6 times for `Random`.
- Every name is a full word: `square_root`, `arctangent`, `maximum_value`. `pi`, `e` and `tau` keep their names.
- One rule says where an operation lives, so there is no `Math`:

| An operation that …                                      | Lives on                                                 |
| -------------------------------------------------------- | -------------------------------------------------------- |
| acts on one value: asks, converts, changes or calculates | that value: `text.trim()`, `16.square_root()`            |
| takes a second value of the same kind                    | the first one: `3.minimum(7)`, `2.power(8)`              |
| builds a value of a type out of many values              | that type: `String.join(", ", names)`                    |
| gives a fixed value of a type                            | that type, or it is a word of the language: `Number.pi()`, `nan` |
| makes a random value                                     | a `Random`: `Random.shared().number()`                   |

- A type that offers one value for everyone names it `shared`. `Random.shared()` is the one everyone uses, seeded by the system's own randomness, never by the clock; `Random.number()` is refused. Every other operation is called on a `Random`: `Random.shared().integer(1, 6)`.
- `Random.new(42)` gives the same numbers every run; two generators with one seed agree.
- `random.range(from, to)` gives every number of the range once, in a shuffled order; not every order is possible. `item` takes a read-only array, so it takes a text too: `Random.shared().item("a")` gives `a`.
- A range, random or counted, is a sequence. `Iterator.range(from, to, step)` is `[from, to)`: `Iterator.range(0, 10)` gives 0 … 9, `Iterator.range(1, 0, -0.25)` gives 1, 0.75, 0.5, 0.25. A fractional step never drifts: `Iterator.range(0, 1, 0.1)` gives ten values, 0 … 0.9.

## Neighbours

- How arrays and texts behave: [Arrays](arrays.md), [Texts](texts.md).
- What a script gets from its host: [Running](running.md).
