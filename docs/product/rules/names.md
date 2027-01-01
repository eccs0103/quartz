# Names

## Gives

Reading a name is enough to know where it was declared.

## Works

- A bare name in an operation is its own data, else a name of its module.
- What a type holds is used only through `this`: `this._count`, `this.size()`. A bare `_count` or `size` is not found.
- In a static operation `this` is the type; in any other operation it is the value.
- `this.size()` runs the `size` of the value's own type, else the one of the type it comes from.
- An operation never hides a type: with an operation named `Number`, the name `Number` still means the type.
- No kind of part gets a way of its own to keep or find its names.

## Neighbours

- Which names a place may hold: [Places](places.md).
- How a name is spelled: [Writing](writing.md).
