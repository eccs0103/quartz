# Extending

## Gives

Any type can be built on, and nobody pays for what they do not extend.

## Works

- Any type can be extended, `Number` and `String` included, and its operations can be replaced. No type is ever refused as a base, except itself: `First() from First()` is refused at its line, also when it goes through other types.
- A child names its parent with the parent's values: `BigCounter(size Number) from Counter(size * 10) { … }`. The parent's private constructor reaches its children.
- A template type may extend another one: `Labeled<C> from Box<C>(content)`.
- Later: an operation that comes from a built-in or library parent uses the child's own operations too.
- A child held as its parent still uses its own operations: an `Integer` held as a `Number` uses the `to_string()` of `Integer`.
- A program pays only for what it extends: one that extends `Number` runs its number code slower, but correctly. Quartz assumes that a type has no children until the program declares one; if that ever misbehaves, every type counts as extended again and still no base is refused.

## Neighbours

- Which operation a name finds: [Names](names.md).
