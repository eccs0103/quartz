# Making

## Gives

Only a type itself decides how its values are made.

## Works

- Every type is written `Counter(count Number) { … }`, with parentheses even when it takes nothing.
- Its data take their values from those parameters: `_count Number : count;`. A parameter never declares data of its type by itself.
- That constructor is always private, with no mark: `Counter(3)` outside the type is refused as not accessible.
- Values reach the outside only through the type's static builders, which call `this(…)`: `static start(count Number) Counter return this(count);`.

## Neighbours

- How a child gives its parent its values: [Extending](extending.md).
