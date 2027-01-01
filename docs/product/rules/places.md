# Places

## Gives

Every part of a program has exactly one place to stand.

## Works

- A module (a file) opens with any number of import lines, then holds only types.
- A type holds only operations and data. Its operations are public for now; its data are always private.
- An operation holds only running code and its own data, never another operation or a type.
- Anything in another place is refused, for example an operation or data placed directly in a module.
- Each place has one list of names, and a repeat is refused: a type cannot hold both `count` as data and `count()`.
- `static` marks what belongs to the type itself: `static range(maximum Number) Sequence<Number> { … }` is called as `Iterator.range(5)`. Without `static`, an operation is called on a value.
- `static` data exists once per type: `static _made Number : 0;`. It is set once, in the order written, when its module is read; a value that needs a type declared further down is not ready yet.
- The body of an operation is a block in braces or one `return`: `length() Number return this._length;`. A lone `;` is refused; an empty body is `{ }`.

## Neighbours

- How a name is found from inside a place: [Names](names.md).
- How a type is written and built: [Making](making.md).
