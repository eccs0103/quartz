# Arrays

## Gives

Nothing changes under your hands unless you asked for an array that changes.

## Works

- A written array, `[1, 2, 3]`, is an `Array`: it can be read, searched and sliced, never changed. `numbers[0] : 9;` is refused.
- A text is a read-only array of characters. An operation that only reads takes an `Array`, so it accepts texts too.
- A `MutableArray<Type>` changes its elements, and sorts, reverses, fills and swaps them. It is an `Array` too, so it goes wherever an `Array` is taken.
- `MutableArray<Type>.filled(length, value)` builds one of any length; `MutableArray<Type>.copy(values)` copies an `Array`.
- No array changes its size.
- An array has no `+`, which would hide a full copy; a text keeps it.
- A search stops at its first match.

## Neighbours

- Containers that grow: [Library](library.md).
- What a search gives when it finds nothing: [Types](types.md).
