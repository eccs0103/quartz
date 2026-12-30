using Shouldly;
using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class ControlFlowTests
{
	[Theory]
	[InlineData("10", "big")]
	[InlineData("5", "middle")]
	[InlineData("1", "small")]
	public void If_ElseChain_TakesFirstTrueBranch(string value, string expected)
	{
		Script.RunMain($"x Number : {value};\nif (x > 5) Console.write(\"big\"); else if (x > 2) {{ Console.write(\"middle\"); }} else Console.write(\"small\");").ShouldPrint(expected);
	}

	[Fact]
	public void If_FalseWithoutElse_DoesNothing()
	{
		Script.RunMain("if (false) Console.write(\"no\");\nConsole.write(\"after\");").ShouldPrint("after");
	}

	[Fact]
	public void If_OptionalBooleanHoldingTrue_Runs()
	{
		Script.RunMain("flag Boolean? : true;\nif (flag) Console.write(\"yes\");").ShouldPrint("yes");
	}

	[Theory]
	[InlineData("if (1) { }", "Expected type 'Boolean', but got 'Number'", 5)]
	[InlineData("if (null) { }", "Expected type 'Boolean', but got 'Null'", 5)]
	[InlineData("while (\"a\") { }", "Expected type 'Boolean', but got 'String'", 8)]
	public void Condition_NotBoolean_IsRefused(string code, string message, int column)
	{
		Script.RunMain(code).ShouldFail(message, 3, column);
	}

	[Fact]
	public void If_DeclarationInBranchBlock_StaysInside()
	{
		Script.RunMain("if (true) { x Number : 1; }\nConsole.write(x);").ShouldFail("Symbol 'x' not found", 4, 15);
	}

	// One instruction without braces is a body of one instruction. The spaces stand where the braces were, so an error names the same place.
	[Theory]
	[InlineData("from \"environment\" use { Console };\nDeveloper() { static main() Null { x Number : 0; if (true) BODY y Number : 9; Console.write(x); Console.write(y); } }")]
	[InlineData("from \"environment\" use { Console };\nDeveloper() { static main() Null { x Number : 0; if (false) BODY y Number : 9; Console.write(x); Console.write(y); } }")]
	[InlineData("from \"environment\" use { Console };\nDeveloper() { static main() Null { x Number : 0; if (false) { } else BODY y Number : 9; Console.write(x); Console.write(y); } }")]
	[InlineData("from \"environment\" use { Console };\nDeveloper() { static main() Null { x Number : 0; if (false) { } else if (true) BODY y Number : 9; Console.write(x); Console.write(y); } }")]
	[InlineData("from \"environment\" use { Console };\nDeveloper() { static main() Null { x Number : 0; if (true) if (true) BODY y Number : 9; Console.write(x); Console.write(y); } }")]
	[InlineData("from \"environment\" use { Console };\nDeveloper() { static main() Null { x Number : 0; steps Sequence<Number> : Iterator.range(2); while (steps.next()) BODY y Number : 9; Console.write(x); Console.write(y); } }")]
	[InlineData("from \"environment\" use { Console };\nDeveloper() { static main() Null { x Number : 0; for (i Number in Iterator.range(2)) BODY y Number : 9; Console.write(x); Console.write(y); } }")]
	[InlineData("from \"environment\" use { Console };\nFoo() { static new() Foo return this(); static run(x Number) Null BODY }\nDeveloper() { static main() Null Console.write(Foo.run(0)); }")]
	[InlineData("from \"environment\" use { Console };\nFoo() { static new() Foo return this(); run(x Number) Null BODY }\nDeveloper() { static main() Null Console.write(Foo.new().run(0)); }")]
	[InlineData("from \"environment\" use { Console };\nDeveloper() { static main() Null BODY }")]
	public void Body_WithoutBraces_IsABodyOfOneInstruction(string code)
	{
		string[] instructions = [";", "y Number : 1;", "i Number : 1;", "x : x + 1;", "Console.write(x);", "return;", "throw Error.new(\"stop\");", "break;", "continue;", "{ y Number : 1; }", "if (x = 0) y Number : 1;", "while (false) y Number : 1;", "for (y Number in [1]) Console.write(y);", "unknown : 1;"];
		foreach (string instruction in instructions)
		{
			Outcome expected = Script.Run(code.Replace("BODY", $"{{ {instruction} }}"));
			Script.Run(code.Replace("BODY", $"  {instruction}  ")).ShouldBe(expected);
		}
	}

	[Fact]
	public void While_CountsUntilFalse()
	{
		Script.RunMain("count Number : 0;\nwhile (count < 3) { count : count + 1; Console.write(count); }").ShouldPrint("1", "2", "3");
	}

	[Fact]
	public void While_FalseAtStart_NeverRuns()
	{
		Script.RunMain("while (false) Console.write(\"no\");\nConsole.write(\"done\");").ShouldPrint("done");
	}

	[Fact]
	public void While_BreakAndContinue()
	{
		Script.RunMain("count Number : 0;\nwhile (true) {\ncount : count + 1;\nif (count = 2) continue;\nif (count = 4) break;\nConsole.write(count);\n}\nConsole.write(\"end\");").ShouldPrint("1", "3", "end");
	}

	[Fact]
	public void While_BodyGetsFreshScopeEachTurn()
	{
		Script.RunMain("count Number : 0;\nwhile (count < 2) { inner Number : count; count : count + 1; Console.write(inner); }").ShouldPrint("0", "1");
	}

	[Fact]
	public void For_OverArray()
	{
		Script.RunMain("for (item Number in [10, 20]) Console.write(item);").ShouldPrint("10", "20");
	}

	[Fact]
	public void For_OverText_GivesCharacters()
	{
		Script.RunMain("for (letter Character in \"ab\") Console.write(letter);").ShouldPrint("a", "b");
	}

	[Fact]
	public void For_OverEmptyText_DoesNothing()
	{
		Script.RunMain("for (letter Character in \"\") Console.write(letter);\nConsole.write(\"done\");").ShouldPrint("done");
	}

	[Fact]
	public void For_OverSequence()
	{
		Script.RunMain("for (number Number in Iterator.range(3)) Console.write(number);").ShouldPrint("0", "1", "2");
	}

	[Fact]
	public void For_WiderType_Accepts()
	{
		Script.RunMain("for (item Any in [1, \"a\"]) Console.write(item);\nfor (maybe Number? in [1]) Console.write(maybe);").ShouldPrint("1", "a", "1");
	}

	[Fact]
	public void For_ItemOfWrongType_IsRefused()
	{
		Script.RunMain("for (item String in [1, 2]) Console.write(item);").ShouldFail("Expected type 'String', but got 'Number'", 3, 21);
	}

	[Fact]
	public void For_UnknownType_IsRefused()
	{
		Script.RunMain("for (item Foo in [1]) { }").ShouldFail("Type 'Foo' not found", 3, 11);
	}

	[Fact]
	public void For_ItemIsReadOnly()
	{
		Script.RunMain("for (item Number in [1]) item : 5;").ShouldFail("Cannot assign to immutable target 'item'", 3, 26);
	}

	[Fact]
	public void For_ItemIsGoneAfterLoop()
	{
		Script.RunMain("for (item Number in [1]) { }\nConsole.write(item);").ShouldFail("Symbol 'item' not found", 4, 15);
	}

	[Theory]
	[InlineData("for (item Number in 5) { }", "No overload for 'Number.next' matches arguments ()")]
	[InlineData("for (item Number in null) { }", "No overload for 'Null.next' matches arguments ()")]
	public void For_OverNonCollection_IsRefused(string code, string message)
	{
		Script.RunMain(code).ShouldFail(message, 3, 1);
	}

	[Fact]
	public void For_BreakAndContinue()
	{
		Script.RunMain("for (number Number in [1, 2, 3, 4]) {\nif (number = 2) continue;\nif (number = 4) break;\nConsole.write(number);\n}").ShouldPrint("1", "3");
	}

	[Fact]
	public void For_ChangingArrayInside_IsSeen()
	{
		Script.RunMain("values MutableArray<Number> : MutableArray<Number>.copy([1, 2]);\nfor (item Number in values) { values[1] : 9; Console.write(item); }").ShouldPrint("1", "9");
	}

	[Fact]
	public void Loops_Nested_BreakLeavesInnerOnly()
	{
		Script.RunMain("for (outer Number in [1, 2]) {\nfor (inner Number in [1, 2, 3]) {\nif (inner = 2) break;\nConsole.write(\"{outer}{inner}\");\n}\n}").ShouldPrint("11", "21");
	}

	[Fact]
	public void Loops_ContinueInNestedBlock_ContinuesLoop()
	{
		Script.RunMain("for (number Number in [1, 2, 3]) {\n{ { if (number = 2) continue; } }\nConsole.write(number);\n}").ShouldPrint("1", "3");
	}

	[Fact]
	public void Return_FromInsideLoops_LeavesOperation()
	{
		Script.Run("from \"environment\" use { Console };\nDeveloper() {\nstatic find(values Array<Number>) Number { for (value Number in values) { while (true) { if (value > 1) return value; break; } } return -1; }\nstatic main() Null { Console.write(this.find([1, 5, 9])); Console.write(this.find([0])); }\n}").ShouldPrint("5", "-1");
	}

	[Fact]
	public void Return_InMain_StopsMain()
	{
		Script.RunMain("Console.write(1);\nreturn;\nConsole.write(2);").ShouldPrint("1");
	}

	[Theory]
	[InlineData("break;", "Unhandled break", 1)]
	[InlineData("continue;", "Unhandled continue", 1)]
	[InlineData("if (true) break;", "Unhandled break", 11)]
	[InlineData("{ continue; }", "Unhandled continue", 3)]
	public void BreakOrContinue_OutsideLoop_IsRefused(string code, string message, int column)
	{
		Script.RunMain(code).ShouldFail(message, 3, column);
	}

	[Fact]
	public void BreakInOperation_DoesNotLeaveCallersLoop()
	{
		Script.Run("from \"environment\" use { Console };\nDeveloper() {\nstatic helper() Null { break; }\nstatic main() Null { while (true) { this.helper(); } }\n}").ShouldFail("Unhandled break", 3, 24);
	}

	[Fact]
	public void ContinueInOperation_DoesNotContinueCallersLoop()
	{
		Script.Run("Developer() {\nstatic helper() Null { continue; }\nstatic main() Null { for (x Number in [1]) this.helper(); }\n}").ShouldFail("Unhandled continue", 2, 24);
	}

	[Fact]
	public void EmptyStatementsAndBlocks_AreAllowed()
	{
		Script.RunMain(";;{}{ ; }\nif (true) ; else ;\nwhile (false) ;\nfor (x Number in [1]) ;\nConsole.write(\"ok\");").ShouldPrint("ok");
	}

	[Fact]
	public void Throw_Error_StopsWithItsMessage()
	{
		Script.RunMain("Console.write(\"before\");\nthrow Error.new(\"Broken {1 + 1}\");\nConsole.write(\"after\");").ShouldFail("Broken 2", 4, 1);
	}

	[Fact]
	public void Throw_InsideOperation_NamesThrowLine()
	{
		Script.Run("Developer() {\nstatic check(value Number) Number {\nif (value < 0) throw Error.new(\"Negative\");\nreturn value;\n}\nstatic main() Null this.check(-1);\n}").ShouldFail("Negative", 3, 16);
	}

	[Fact]
	public void Throw_ChildOfError_UsesItsMessage()
	{
		Script.Run("Loud(message String) from Error(Error.new(message)) {\nstatic of(message String) Loud return this(message);\nmessage() String return \"LOUD\";\n}\nDeveloper() {\nstatic main() Null throw Loud.of(\"quiet\");\n}").ShouldFail("LOUD", 6, 20);
	}

	[Theory]
	[InlineData("throw 5;", "Expected type 'Error', but got 'Number'", 7)]
	[InlineData("throw \"text\";", "Expected type 'Error', but got 'String'", 7)]
	[InlineData("throw null;", "Expected type 'Error', but got 'Null'", 7)]
	public void Throw_NotError_IsRefused(string code, string message, int column)
	{
		Script.RunMain(code).ShouldFail(message, 3, column);
	}

	[Fact]
	public void Error_Message_ReadsBack()
	{
		Script.RunMain("Console.write(Error.new(\"text\").message());").ShouldPrint("text");
	}

	[Fact]
	public void Throw_ListsCallsFromThrowOutward()
	{
		Script.Run("Developer() {\nstatic check(value Number) Number {\nif (value < 0) throw Error.new(\"Negative\");\nreturn value;\n}\nstatic main() Null this.check(-1);\n}").Output.ShouldBe("Error: Negative\n    at script.qrz, Developer.check (line 3 column 16)\n    at script.qrz, Developer.main (line 6 column 20)\n");
	}

	[Fact]
	public void Throw_InRecursion_CollapsesRepeatedCalls()
	{
		Script.Run("Developer() {\nstatic down(count Number) Null {\nif (count = 0) throw Error.new(\"Bottom\");\nthis.down(count - 1);\n}\nstatic main() Null this.down(3);\n}").Output.ShouldBe("Error: Bottom\n    at script.qrz, Developer.down (line 3 column 16)\n    at script.qrz, Developer.down (line 4 column 1)\n    [previous line repeated 2 more times]\n    at script.qrz, Developer.main (line 6 column 20)\n");
	}
}
