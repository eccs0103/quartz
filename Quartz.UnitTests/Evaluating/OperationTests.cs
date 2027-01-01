using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class OperationTests
{
	private const string Imports = "from \"environment\" use { Console };\n";

	[Fact]
	public void Main_Runs()
	{
		Script.Run($"{Imports}Developer() {{\nstatic main() Null return Console.write(\"hello\");\n}}").ShouldPrint("hello");
	}

	[Theory]
	[InlineData("")]
	[InlineData("from \"environment\" use { Console };")]
	[InlineData("Developer() { static helper() Null { } }")]
	[InlineData("Developer() { static main(value Number) Null { } }")]
	[InlineData("Developer() { main() Null { } }")]
	[InlineData("Developer() { main Number : 1; }")]
	[InlineData("Program() { static main() Null { } }")]
	public void Main_Missing_IsRefused(string code)
	{
		Script.Run(code).ShouldFail("Function 'main' not found", 1, 1);
	}

	[Fact]
	public void Main_WithResultOtherThanNull_ResultIsChecked()
	{
		Script.Run("Developer() { static main() Number { return \"x\"; } }").ShouldFail("Expected type 'Number', but got 'String'", 1, 45);
	}

	[Fact]
	public void Main_ReturningNumber_Runs()
	{
		Script.Run($"{Imports}Developer() {{\nstatic main() Number {{ Console.write(1); return 2; }}\n}}").ShouldPrint("1");
	}

	[Fact]
	public void Operation_WithParametersAndResult()
	{
		Script.Run($"{Imports}Developer() {{\nstatic add(left Number, right Number) Number return left + right;\nstatic main() Null return Console.write(this.add(2, 3));\n}}").ShouldPrint("5");
	}

	[Theory]
	[InlineData("result Number : Step.number(\"left\") + Step.number(\"right\");", "left", "right")]
	[InlineData("Step.box(\"target\").take(Step.number(\"first\"), Step.number(\"second\"));", "target", "first", "second")]
	[InlineData("result Number : Step.list(\"list\")[Step.number(\"index\")];", "list", "index")]
	[InlineData("Step.list(\"list\")[Step.number(\"index\")] : Step.number(\"value\");", "list", "index", "value")]
	public void Expression_RunsLeftToRight(string statement, params string[] lines)
	{
		Script.Run($"{Imports}Step() {{\nstatic make() Step return this();\nstatic box(name String) Step {{ Console.write(name); return Step.make(); }}\nstatic number(name String) Number {{ Console.write(name); return 0; }}\nstatic list(name String) MutableArray<Number> {{ Console.write(name); return MutableArray<Number>.filled(1, 0); }}\ntake(first Number, second Number) Null {{ }}\n}}\nDeveloper() {{\nstatic main() Null {{ {statement} }}\n}}").ShouldPrint(lines);
	}

	[Fact]
	public void Operation_DeclaredAfterMain_IsCallable()
	{
		Script.Run($"{Imports}Developer() {{\nstatic main() Null return Console.write(this.later());\nstatic later() Number {{ return 5; }}\n}}").ShouldPrint("5");
	}

	[Fact]
	public void Operation_Overloads_ChooseByArgumentTypes()
	{
		Script.Run($"{Imports}Developer() {{\nstatic describe(x Number) String return \"number\";\nstatic describe(x String) String return \"text\";\nstatic describe(x Any) String return \"any\";\nstatic describe() String return \"none\";\nstatic main() Null {{ Console.write(this.describe(1)); Console.write(this.describe(\"a\")); Console.write(this.describe(true)); Console.write(this.describe()); }}\n}}").ShouldPrint("number", "text", "any", "none");
	}

	[Fact]
	public void Operation_OptionalParameter_TakesNull()
	{
		Script.Run($"{Imports}Developer() {{\nstatic show(x Number?) Null return Console.write(x);\nstatic main() Null {{ this.show(null); this.show(4); }}\n}}").ShouldPrint("null", "4");
	}

	[Fact]
	public void Operation_Recursion()
	{
		Script.Run($"{Imports}Developer() {{\nstatic factorial(n Number) Number {{ if (n <= 1) return 1; return n * this.factorial(n - 1); }}\nstatic main() Null return Console.write(this.factorial(10));\n}}").ShouldPrint("3628800");
	}

	[Fact]
	public void Operation_MutualRecursion()
	{
		Script.Run($"{Imports}Developer() {{\nstatic is_even(n Number) Boolean {{ if (n = 0) return true; return this.is_odd(n - 1); }}\nstatic is_odd(n Number) Boolean {{ if (n = 0) return false; return this.is_even(n - 1); }}\nstatic main() Null return Console.write(this.is_even(10));\n}}").ShouldPrint("true");
	}

	[Fact]
	public void Operation_DeepRecursion_Works()
	{
		Script.Run($"{Imports}Developer() {{\nstatic down(n Number) Number {{ if (n = 0) return 0; return this.down(n - 1); }}\nstatic main() Null return Console.write(this.down(100));\n}}").ShouldPrint("0");
	}

	[Fact]
	public void Operation_TooDeepRecursion_IsRefusedAtCall()
	{
		Script.Run($"{Imports}Developer() {{\nstatic down(n Number) Number {{ if (n = 0) return 0; return this.down(n - 1); }}\nstatic main() Null return Console.write(this.down(100000));\n}}").ShouldFail("Call stack is too deep", 3, 60);
	}

	[Fact]
	public void Operation_TooDeepRecursion_LeavesRuntimeUsable()
	{
		Script.Run("Developer() {\nstatic down(n Number) Number return this.down(n);\nstatic main() Null return this.down(1);\n}").ShouldFail("Call stack is too deep", 2, 37);
		Script.Run($"{Imports}Developer() {{\nstatic down(n Number) Number {{ if (n = 0) return 0; return this.down(n - 1); }}\nstatic main() Null return Console.write(this.down(100));\n}}").ShouldPrint("0");
	}

	[Fact]
	public void Operation_DoesNotSeeCallersData()
	{
		Script.Run($"{Imports}Developer() {{\nstatic helper() Null return Console.write(secret);\nstatic main() Null {{ secret Number : 1; this.helper(); }}\n}}").ShouldFail("Symbol 'secret' not found", 3, 43);
	}

	[Fact]
	public void Operation_ParameterIsReadOnly()
	{
		Script.Run("Developer() {\nstatic helper(x Number) Null { x : 2; }\nstatic main() Null return this.helper(1);\n}").ShouldFail("Cannot assign to immutable target 'x'", 2, 32);
	}

	[Fact]
	public void Operation_ParameterArrayCanChange()
	{
		Script.Run($"{Imports}Developer() {{\nstatic fill(values MutableArray<Number>) Null return values[0] : 7;\nstatic main() Null {{ values MutableArray<Number> : MutableArray<Number>.copy([1]); this.fill(values); Console.write(values); }}\n}}").ShouldPrint("[7]");
	}

	[Fact]
	public void Operation_WithoutReturn_GivesNull()
	{
		Script.Run($"{Imports}Developer() {{\nstatic helper() Null {{ }}\nstatic main() Null return Console.write(this.helper());\n}}").ShouldPrint("null");
	}

	[Theory]
	[InlineData("static helper() Number { }", "Expected type 'Number', but got 'Null'", 17)]
	[InlineData("static helper() Number { return; }", "Expected type 'Number', but got 'Null'", 26)]
	[InlineData("static helper() Number { return \"x\"; }", "Expected type 'Number', but got 'String'", 33)]
	[InlineData("static helper() Null { return 1; }", "Expected type 'Null', but got 'Number'", 31)]
	public void Operation_WrongResult_IsRefusedAtReturn(string code, string message, int column)
	{
		Script.Run($"Developer() {{\n{code}\nstatic main() Null return this.helper();\n}}").ShouldFail(message, 2, column);
	}

	[Fact]
	public void Operation_OptionalResult_TakesNull()
	{
		Script.Run($"{Imports}Developer() {{\nstatic helper() Number? return null;\nstatic main() Null return Console.write(this.helper());\n}}").ShouldPrint("null");
	}

	[Theory]
	[InlineData("Console.write(1);")]
	[InlineData("this._x : 2;")]
	[InlineData("1 + 2;")]
	[InlineData("x Number : 5;")]
	[InlineData("if (true) return;")]
	[InlineData("while (false) return;")]
	[InlineData("for (x Number in [1]) return;")]
	[InlineData("throw Error.new(\"stop\");")]
	[InlineData("break;")]
	public void Operation_BodyWithoutBracesOrReturn_IsRefused(string body)
	{
		Script.Run($"Developer() {{\nstatic main() Null {body}\n}}").ShouldFail("Expected {", 2, 20);
	}

	[Theory]
	[InlineData(";")]
	[InlineData("{ }")]
	[InlineData("return;")]
	[InlineData("return null;")]
	public void Operation_ShortestBody_GivesNull(string body)
	{
		Script.Run($"{Imports}Developer() {{\nstatic helper() Null {body}\nstatic main() Null return Console.write(this.helper());\n}}").ShouldPrint("null");
	}

	[Theory]
	[InlineData("return this._x : 5;", "5 [0]")]
	[InlineData("return this._items[0] : 5;", "1 [5]")]
	[InlineData("{ x Number : 2; return x : 5; }", "1 [0]")]
	public void Return_Assignment_StoresAndGivesNull(string body, string printed)
	{
		Script.Run($"{Imports}Developer() {{\nstatic _x Number : 1;\nstatic _items MutableArray<Number> : MutableArray<Number>.filled(1, 0);\nstatic helper() Null {body}\nstatic main() Null {{ Console.write(this.helper()); Console.write(\"{{this._x}} {{this._items}}\"); }}\n}}").ShouldPrint("null", printed);
	}

	[Fact]
	public void Return_AssignmentAsAnotherType_IsRefused()
	{
		Script.Run("Developer() {\nstatic _x Number : 1;\nstatic helper() Number return this._x : 5;\nstatic main() Null { this.helper(); }\n}").ShouldFail("Expected type 'Number', but got 'Null'");
	}

	[Theory]
	[InlineData("Console.write(x : 3);")]
	[InlineData("if (x : 3) { }")]
	[InlineData("return (x : 3);")]
	public void Assignment_InsideAnExpression_IsRefused(string code)
	{
		Script.RunMain($"x Number : 1;\n{code}").ShouldFail("Unexpected :");
	}

	[Theory]
	[InlineData("static helper(x Number) Null { }\nstatic main() Null return this.helper(\"a\");", "No overload for 'Developer.helper' matches arguments (String)", 3, 27)]
	[InlineData("static helper(x Number) Null { }\nstatic main() Null return this.helper();", "No overload for 'Developer.helper' matches arguments ()", 3, 27)]
	[InlineData("static helper(x Number) Null { }\nstatic main() Null return this.helper(1, 2);", "No overload for 'Developer.helper' matches arguments (Number, Number)", 3, 27)]
	[InlineData("static main() Null return missing();", "Type 'missing' not found", 2, 27)]
	[InlineData("static main() Null { x Number : 1; x(); }", "Type 'x' not found", 2, 36)]
	[InlineData("static main() Null return (1)();", "'1' is not callable", 2, 28)]
	[InlineData("static main() Null return \"a\"();", "'\"a\"' is not callable", 2, 27)]
	[InlineData("static main() Null return \"a\\\"b\\tc\"();", "'\"a\\\"b\\tc\"' is not callable", 2, 27)]
	[InlineData("static main() Null return Number(5);", "Symbol 'Number' is not accessible", 2, 27)]
	[InlineData("static main() Null return Number();", "Symbol 'Number' is not accessible", 2, 27)]
	public void Call_Wrong_IsRefused(string code, string message, int line, int column)
	{
		Script.Run($"Developer() {{\n{code}\n}}").ShouldFail(message, line, column);
	}

	[Theory]
	[InlineData("static helper(x Number) Null { }\nstatic helper(y Number) Null { }\nstatic main() Null { }", "Symbol 'helper(Number)' is already declared", 3, 8)]
	[InlineData("static main() Null { }\nstatic main() Null { }", "Symbol 'main()' is already declared", 3, 8)]
	[InlineData("helper(x Number) Null { }\nhelper(y Number) Null { }\nstatic main() Null { }", "Symbol 'helper(Number)' is already declared", 3, 1)]
	[InlineData("static helper(x Foo) Null { }\nstatic main() Null { }", "Type 'Foo' not found", 2, 17)]
	[InlineData("static helper() Foo { }\nstatic main() Null { }", "Type 'Foo' not found", 2, 17)]
	[InlineData("static helper(x Number, x String) Null { }\nstatic main() Null return this.helper(1, \"a\");", "Symbol 'x' is already declared", 2, 25)]
	public void Declare_WrongOperation_IsRefused(string code, string message, int line, int column)
	{
		Script.Run($"Developer() {{\n{code}\n}}").ShouldFail(message, line, column);
	}

	[Theory]
	[InlineData("value Number : 1;\nvalue() Null { }", "Symbol 'value()' is already declared", 3, 1)]
	[InlineData("value Number : 1;\nstatic value() Null { }", "Symbol 'value()' is already declared", 3, 8)]
	[InlineData("value Number : 1;\nvalue String : \"a\";", "Symbol 'value' is already declared", 3, 1)]
	public void Operation_NamedLikeData_IsRefused(string code, string message, int line, int column)
	{
		Script.Run($"Developer() {{\n{code}\nstatic main() Null {{ }}\n}}").ShouldFail(message, line, column);
	}

	[Fact]
	public void Operation_GenericParameter()
	{
		Script.Run($"{Imports}Developer() {{\nstatic total(values Array<Number>) Number {{ sum Number : 0; for (value Number in values) sum : sum + value; return sum; }}\nstatic main() Null return Console.write(this.total([1, 2, 3]));\n}}").ShouldPrint("6");
	}

	[Fact]
	public void Operation_TextIsAnArrayOfCharacters()
	{
		Script.Run($"{Imports}Developer() {{\nstatic count(values Array<Character>) Number return values.length();\nstatic main() Null return Console.write(this.count(\"abc\"));\n}}").ShouldPrint("3");
	}

	[Fact]
	public void Operation_ArgumentsRunOnceInOrder()
	{
		Script.Run($"{Imports}Developer() {{\nstatic side(value Number) Number {{ Console.write(value); return value; }}\nstatic pair(left Number, right Number) Number return left + right;\nstatic main() Null return Console.write(this.pair(this.side(1), this.side(2)));\n}}").ShouldPrint("1", "2", "3");
	}

	[Theory]
	[InlineData("Counter()", "Counter")]
	[InlineData("Shelf<C>()", "Shelf<Number>")]
	public void Operation_BareName_IsNotFound(string declaration, string type)
	{
		Script.Run($"{Imports}{declaration} {{ static new() {declaration.Replace("()", string.Empty)} return this(); size() Number return 1; show() Null return Console.write(size); }}\nDeveloper() {{ static main() Null return {type}.new().show(); }}").ShouldFail("Symbol 'size' not found");
	}

	[Theory]
	[InlineData("Counter()", "Counter")]
	[InlineData("Shelf<C>()", "Shelf<Number>")]
	public void Operation_NamedLikeType_KeepsTheType(string declaration, string type)
	{
		Script.Run($"{Imports}{declaration} {{ static new() {declaration.Replace("()", string.Empty)} return this(); Number() Number return 1; show() Number return this.Number(); }}\nDeveloper() {{ static main() Null return Console.write({type}.new().show()); }}").ShouldPrint("1");
	}
}
