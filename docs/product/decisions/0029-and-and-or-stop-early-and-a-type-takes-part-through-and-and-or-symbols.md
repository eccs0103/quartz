---
status: superseded by 0030
date: 2026-12-03
decision-makers: project author
---

# And and or stop early, and a type takes part in them through & and |

## Context and Problem Statement

[0018](0018-and-and-or-stop-when-the-answer-is-known.md) left open whether `&` and `|` stop when the answer is known. Quartz plans operator overloading, and an overloaded operator is an ordinary operation: both sides are computed before it runs, so it can never stop early. Stopping early and overloading cannot both hold for the same operator. This record takes over 0018.

## Considered Options

1. `&` and `|` stop early on booleans and can be overloaded on other types
2. New words `and` and `or` always stop early and are never overloaded directly; a type takes part in them by overloading `&` and `|`, as in C#
3. Overloadable words `and`, `or`, `not`, with no early stop

## Decision Outcome

Chosen option: "`and` and `or` always stop early; a type takes part through `&` and `|`", because a check such as `user != null and user.name()` must always be safe, and a script's own types should still work with the logic words.

1. `and` and `or` always stop when the answer is known: the right side runs only when needed.
2. They are never overloaded directly. A type takes part by overloading `&` and `|`: `left and right` gives `left` when `left` already decides the answer, else `left & right`. How a type says that its value decides the answer is chosen when operator overloading is built.
3. `&` and `|` always run both sides and can be overloaded.
4. `!`, `=`, `!=`, `<`, `>`, `<=` and `>=` stay symbols and can be overloaded. There is no word `not`: it would ask for words for every comparison as well.

Not built yet: today `&` and `|` are the only logic operators, and they run both sides.

### Consequences

- Good, because a check before its use is always safe with `and` and `or`, whatever the types.
- Good, because a script's own type joins the logic words without being able to break their early stop.
- Bad, because booleans have two spellings, `and` and `&`, that differ only in stopping early.

### Confirmation

Once built: `false and fail()` and `true or fail()` never run `fail`; `false & fail()` runs it.

## More Information

- Confidence: Stated
- Evidence: owner decision in conversation (local)
