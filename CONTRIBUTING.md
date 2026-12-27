# Contributing

## Shapes

Quartz is built from a few shapes. A new feature fits into them; it never bends one. `ShapeTests` checks the marked ones: when it is red, change the new code, not the test.

| Shape                                                                                                                  | Checked                      |
| ---------------------------------------------------------------------------------------------------------------------- | ---------------------------- |
| Containers are folders, `Variable` and `Value` are files. A folder has a name and one `Layer`, and keeps nothing else. | `ShapeTests`                 |
| A name that a layer does not hold is looked for in the next layer.                                                     | by eye                       |
| A container registers and reads exactly the kinds that Quartz lets this type declare.                                  | `ShapeTests`                 |
| `grammar.ebnf` is the source: each `Parse…` function has its rule there.                                               | `ShapeTests`                 |
| `Compiler` has one `Visit` for each node and nothing else.                                                             | `ShapeTests`                 |
| `Frame` keeps names, `Emitter` makes code, `Typed` is one value.                                                       | by eye                       |
| Built-in modules are Quartz scripts written in C#: every body is complete, with no helper.                             | `ShapeTests`                 |
| Everything runs left to right.                                                                                         | `Expression_RunsLeftToRight` |
| Similar parts look alike: a change to one is a change to all.                                                          | by eye                       |
