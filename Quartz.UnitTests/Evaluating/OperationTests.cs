using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class OperationTests
{
	private const string Imports = "from \"system\" use { Console };\n";

	[Fact]
	public void Main_Runs()
	{
		Script.Run($"{Imports}main() Null Console.write(\"hello\");").ShouldPrint("hello");
	}

	[Theory]
	[InlineData("")]
	[InlineData("from \"system\" use { Console };")]
	[InlineData("helper() Null { }")]
	[InlineData("main(value Number) Null { }")]
	[InlineData("main Number : 1;")]
	public void Main_Missing_IsRefused(string code)
	{
		Script.Run(code).ShouldFail("Function 'main' not found", 1, 1);
	}

	[Fact]
	public void Main_WithResultOtherThanNull_ResultIsChecked()
	{
		Script.Run("main() Number { return \"x\"; }").ShouldFail("Expected type 'Number', but got 'String'", 1, 1);
	}

	[Fact]
	public void Main_ReturningNumber_Runs()
	{
		Script.Run($"{Imports}main() Number {{ Console.write(1); return 2; }}").ShouldPrint("1");
	}

	[Fact]
	public void Operation_WithParametersAndResult()
	{
		Script.Run($"{Imports}add(left Number, right Number) Number return left + right;\nmain() Null Console.write(add(2, 3));").ShouldPrint("5");
	}

	[Fact]
	public void Operation_DeclaredAfterMain_IsCallable()
	{
		Script.Run($"{Imports}main() Null Console.write(later());\nlater() Number {{ return 5; }}").ShouldPrint("5");
	}

	[Fact]
	public void Operation_Overloads_ChooseByArgumentTypes()
	{
		Script.Run($"{Imports}describe(x Number) String return \"number\";\ndescribe(x String) String return \"text\";\ndescribe(x Any) String return \"any\";\ndescribe() String return \"none\";\nmain() Null {{ Console.write(describe(1)); Console.write(describe(\"a\")); Console.write(describe(true)); Console.write(describe()); }}").ShouldPrint("number", "text", "any", "none");
	}

	[Fact]
	public void Operation_OptionalParameter_TakesNull()
	{
		Script.Run($"{Imports}show(x Number?) Null Console.write(x);\nmain() Null {{ show(null); show(4); }}").ShouldPrint("null", "4");
	}

	[Fact]
	public void Operation_Recursion()
	{
		Script.Run($"{Imports}factorial(n Number) Number {{ if (n <= 1) return 1; return n * factorial(n - 1); }}\nmain() Null Console.write(factorial(10));").ShouldPrint("3628800");
	}

	[Fact]
	public void Operation_MutualRecursion()
	{
		Script.Run($"{Imports}is_even(n Number) Boolean {{ if (n = 0) return true; return is_odd(n - 1); }}\nis_odd(n Number) Boolean {{ if (n = 0) return false; return is_even(n - 1); }}\nmain() Null Console.write(is_even(10));").ShouldPrint("true");
	}

	[Fact]
	public void Operation_DeepRecursion_Works()
	{
		Script.Run($"{Imports}down(n Number) Number {{ if (n = 0) return 0; return down(n - 1); }}\nmain() Null Console.write(down(100));").ShouldPrint("0");
	}

	[Fact]
	public void Operation_TooDeepRecursion_IsRefusedAtCall()
	{
		Script.Run($"{Imports}down(n Number) Number {{ if (n = 0) return 0; return down(n - 1); }}\nmain() Null Console.write(down(100000));").ShouldFail("Call stack is too deep", 2, 53);
	}

	[Fact]
	public void Operation_TooDeepRecursion_LeavesRuntimeUsable()
	{
		Script.Run("down(n Number) Number return down(n);\nmain() Null down(1);").ShouldFail("Call stack is too deep", 1, 30);
		Script.Run($"{Imports}down(n Number) Number {{ if (n = 0) return 0; return down(n - 1); }}\nmain() Null Console.write(down(100));").ShouldPrint("0");
	}

	[Fact]
	public void Operation_DoesNotSeeCallersData()
	{
		Script.Run($"{Imports}helper() Null Console.write(secret);\nmain() Null {{ secret Number : 1; helper(); }}").ShouldFail("Variable 'secret' not found", 2, 29);
	}

	[Fact]
	public void Operation_ParameterIsReadOnly()
	{
		Script.Run("helper(x Number) Null { x : 2; }\nmain() Null helper(1);").ShouldFail("Cannot assign to immutable target 'x'", 1, 25);
	}

	[Fact]
	public void Operation_ParameterArrayCanChange()
	{
		Script.Run($"{Imports}fill(values Array<Number>) Null values[0] : 7;\nmain() Null {{ values Array<Number> : [1]; fill(values); Console.write(values); }}").ShouldPrint("[7]");
	}

	[Fact]
	public void Operation_WithoutReturn_GivesNull()
	{
		Script.Run($"{Imports}helper() Null {{ }}\nmain() Null Console.write(helper());").ShouldPrint("null");
	}

	[Theory]
	[InlineData("helper() Number { }", "Expected type 'Number', but got 'Null'")]
	[InlineData("helper() Number { return; }", "Expected type 'Number', but got 'Null'")]
	[InlineData("helper() Number { return \"x\"; }", "Expected type 'Number', but got 'String'")]
	[InlineData("helper() Null { return 1; }", "Expected type 'Null', but got 'Number'")]
	public void Operation_WrongResult_IsRefusedAtCall(string code, string message)
	{
		Script.Run($"{code}\nmain() Null helper();").ShouldFail(message, 2, 13);
	}

	[Fact]
	public void Operation_OptionalResult_TakesNull()
	{
		Script.Run($"{Imports}helper() Number? return null;\nmain() Null Console.write(helper());").ShouldPrint("null");
	}

	[Theory]
	[InlineData("helper(x Number) Null { }\nmain() Null helper(\"a\");", "No overload for 'helper' matches arguments (String)", 2, 13)]
	[InlineData("helper(x Number) Null { }\nmain() Null helper();", "No overload for 'helper' matches arguments ()", 2, 13)]
	[InlineData("helper(x Number) Null { }\nmain() Null helper(1, 2);", "No overload for 'helper' matches arguments (Number, Number)", 2, 13)]
	[InlineData("main() Null missing();", "Operator 'missing' not found", 1, 13)]
	[InlineData("main() Null { x Number : 1; x(); }", "Operator 'x' not found", 1, 29)]
	[InlineData("main() Null (1)();", "'1' is not callable", 1, 14)]
	[InlineData("main() Null \"a\"();", "'\"a\"' is not callable", 1, 13)]
	[InlineData("main() Null Number(5);", "Operator 'Number' not found", 1, 13)]
	[InlineData("main() Null Number();", "Operator 'Number' not found", 1, 13)]
	public void Call_Wrong_IsRefused(string code, string message, int line, int column)
	{
		Script.Run(code).ShouldFail(message, line, column);
	}

	[Theory]
	[InlineData("helper(x Number) Null { }\nhelper(y Number) Null { }\nmain() Null { }", "Symbol 'helper(Number)' is already declared", 2, 1)]
	[InlineData("main() Null { }\nmain() Null { }", "Symbol 'main()' is already declared", 2, 1)]
	[InlineData("helper(x Foo) Null { }\nmain() Null { }", "Type 'Foo' not found", 1, 10)]
	[InlineData("helper() Foo { }\nmain() Null { }", "Type 'Foo' not found", 1, 10)]
	[InlineData("helper(x Number, x String) Null { }\nmain() Null helper(1, \"a\");", "Symbol 'x' is already declared", 1, 18)]
	public void Declare_WrongOperation_IsRefused(string code, string message, int line, int column)
	{
		Script.Run(code).ShouldFail(message, line, column);
	}

	[Fact]
	public void Operation_NamedLikeData_IsRefused()
	{
		Script.Run("value Number : 1;\nvalue() Null { }\nmain() Null { }").ShouldFail("Symbol 'value()' is already declared", 2, 1);
	}

	[Fact]
	public void Operation_GenericParameter()
	{
		Script.Run($"{Imports}total(values Array<Number>) Number {{ sum Number : 0; for (value Number in values) sum : sum + value; return sum; }}\nmain() Null Console.write(total([1, 2, 3]));").ShouldPrint("6");
	}

	[Fact]
	public void Operation_TextIsAnImmutableArrayOfCharacters()
	{
		Script.Run($"{Imports}count(values ImmutableArray<Character>) Number return values.length();\nmain() Null Console.write(count(\"abc\"));").ShouldPrint("3");
	}

	[Fact]
	public void Operation_ArgumentsRunOnceInOrder()
	{
		Script.Run($"{Imports}side(value Number) Number {{ Console.write(value); return value; }}\npair(left Number, right Number) Number return left + right;\nmain() Null Console.write(pair(side(1), side(2)));").ShouldPrint("1", "2", "3");
	}
}
