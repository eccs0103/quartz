# Texts

## Gives

Text is written one way, and a typing mistake in it is caught at its place.

## Works

- There is one kind of text, with no mark in front, such as `t"…"`.
- Every text takes data of any type in braces: `"Hello {name}, you are {age}"`, `"{age + 1}"`. A real `{` is written `\{`: `"\{name}"` gives `{name}`. Empty braces add nothing: `"[{}]"` gives `[]`. A `{` without its `}` is refused with its line and column.
- A text or a character ends with its line, so a forgotten quote never swallows the code below. A line break between the two quotes is refused, at the line and column of the first quote.
- The nine escapes are `\n` (new line, `"one\ntwo"` gives two lines), `\t` (tab), `\r` (carriage return), `\0` (character zero), `\\`, `\"`, `\'`, `\{` and `\}`. Any other `\` is refused at its line and column, `"a\qb"` for example.
- A character is not a one-letter text: `'a'` is a `Character` and `"a"` is a `String`; `"ab"[0]` gives the character `'a'`.

## Neighbours

- Which operations a text has: [Library](library.md).
- What can be done with the characters of a text: [Arrays](arrays.md).
