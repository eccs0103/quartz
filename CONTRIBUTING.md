# Contributing

Quartz is built from a few shapes, and a new feature fits into them. When a test below is red, change the new code, not the test.

| Shape                                                                                         | Test                                            |
| --------------------------------------------------------------------------------------------- | ----------------------------------------------- |
| A container has no functions beside those of its registry.                                    | `Containers_HaveNoFunctionsBesideTheirRegistry` |
| A container registers and reads exactly the kinds that Quartz lets this type declare.         | `Containers_RegisterOnlyWhatQuartzDeclares`     |
| Only a registry finds things by name; `Variable` opens its own value.                         | `Search_BelongsToRegistries`                    |
| A container is a folder: it has a name and one `Layer`, and keeps nothing else.               | `Containers_KeepNothingBesideTheirLayer`        |
| Only `Layer` stores things, and it can only register, read and list them.                     | `Storage_IsOneLayer`                            |
| Members and types of one kind have one name.                                                  | `Names_FollowTheirFamily`                       |
| `Compiler` has one `Visit` for each node and nothing else.                                    | `Compiler_HasOnlyVisits`                        |
| Built-in modules are Quartz scripts written in C#: every body is complete, with no helper.    | `BuiltInModules_HaveNoHelpers`                  |
| A module is a `NativeModule`, `ScriptModule` or `Substitution`: only a constructor.           | `Modules_HaveOnlyAConstructor`                  |
| A module is listed in its parent, as a folder stands inside its parent folder.                | `Modules_AreListedInTheirParent`                |
| Builders only declare: `DeclareClass`, `DeclareData` and `DeclareOperation`, static ones too. | `Builders_OnlyDeclare`                          |
| Built-in modules and builders never use the compiler.                                         | `BuiltInModules_NeverUseTheCompiler`            |
| A built-in module is a script if it can be; in a native one, native operations are preferred. | `BuiltIns_AreScriptsThenNative`                 |
| A child type can replace every operation of a built-in type, native ones included.            | `Child_OfBuiltInType_ReplacesEveryOperation`    |
| Every call finds its operation in a `Site`, also when the types are known only while running. | `Calls_AreSearchedOnlyInSites`                  |
| A value keeps the type it was created with: no two types share one C# type, except `Value`.   | `Representations_BelongToOneType`               |
| `Frame` keeps names in its layer and nothing else.                                            | `Frames_KeepNothingBesideTheirLayer`            |
| `grammar.ebnf` is the source: each `Parse…` function has its rule there.                      | `Parser_FollowsTheGrammar`                      |
| Everything runs left to right.                                                                | `Expression_RunsLeftToRight`                    |
| A body without braces is a body of one instruction.                                           | `Body_WithoutBraces_IsABodyOfOneInstruction`    |
| This file is one table: each row is one rule and the test that guards it.                     | `Contributing_IsOneTable`                       |
