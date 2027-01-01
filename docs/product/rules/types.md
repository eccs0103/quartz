# Types

## Gives

A value is always what its declaration says.

## Works

- Every value keeps its declared type: `x Number : "a";` is refused. Types are strict for good; Quartz will never be loosely typed, where a text quietly turns into something else.
- There are no unions: `Number | String` is refused. An operation that accepts several types is written as several overloads, which say the same without the mess of a long list of types.
- A missing value is never taken as `null` by itself. Data whose type is not `Nullable<Type>` starts with a value: `x Number;` is refused, `x Nullable<Number>;` holds `null`. This holds for static data too.
- `Nullable<Type>` holds a `Type` or points nowhere (`null`).
- `Null` is a type with its own operations; it holds only `null`: `x Null : 5;` is refused.
- A search that finds nothing gives `null`: `"Hello".index_of("z")` gives `null`, `"Hello".index_of("l")` gives `2`.
- A script writes a template type on the type line: `Node<C>(content C) { … }`. The names in angle brackets stand for types the user picks: `Node<Number>`. A wrong type is refused where it is written: `Node<Number>.of("a")`.
- Quartz's own templates name their types with one letter, `Map<K, V>`, until a better naming is found; scripts name them freely.

## Neighbours

- How a type is written and built: [Making](making.md).
- Which type may come from which: [Extending](extending.md).
