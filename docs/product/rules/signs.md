# Signs

## Gives

An operator always keeps its school meaning.

## Works

- `a = b` asks `a.is_equal(b)`; a type decides its equality by declaring its own `is_equal`.
- `a != b` is always `!(a = b)`: `nan != nan` gives `false`.
- `a <= b` is always `(a < b) or (a = b)`, and `a >= b` the same with `>`. It is allowed exactly when `a < b` is; a refusal names `<`. `nan <= nan` gives `true`.
- `and` and `or` are the only operators that join two logic values. They always stop when the answer is known, `false and fail()` never runs `fail`, and are never overloaded directly.
- They are words because only they stop early; `!`, `!=` and the comparisons are signs. `&&`, `||`, `&`, `|` and `not` are no part of the language: a word `not` would pull every comparison into words, and `3 >= 6.minimum(n)` would become a sentence.
- `nan` and `infinity` are words of the language, like `null`, `true` and `false`; they cannot be overwritten or used as names. `-infinity` is written with a minus.
- `nan = nan` is `true`, so `value = nan` is the check: `0 / 0 = nan` gives `true`.
- Later: a type joins `and` and `or` through its operations `[and]` and `[or]`: `left and right` gives `left` when `left` already decides the answer, else `left [and] right`.
- Later: a type that overrides `!`, `<` or `>` is honoured by `!=`, `<=` and `>=` too.

## Neighbours

- `:`, which assigns: [Writing](writing.md).
