using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class IteratorTests
{
	private static Outcome List(string range)
	{
		return Script.RunMain($"for (item Any in {range}) Console.write(item);");
	}

	[Theory]
	[InlineData("Iterator.range(5)", new[] { "0", "1", "2", "3", "4" })]
	[InlineData("Iterator.range(0)", new string[0])]
	[InlineData("Iterator.range(-2)", new string[0])]
	[InlineData("Iterator.range(2.5)", new[] { "0", "1", "2" })]
	[InlineData("Iterator.range(3, 7)", new[] { "3", "4", "5", "6" })]
	[InlineData("Iterator.range(7, 3)", new string[0])]
	[InlineData("Iterator.range(0.5, 3)", new[] { "0.5", "1.5", "2.5" })]
	[InlineData("Iterator.range(-2, 1)", new[] { "-2", "-1", "0" })]
	[InlineData("Iterator.range(0, 10, 3)", new[] { "0", "3", "6", "9" })]
	[InlineData("Iterator.range(0, 9, 3)", new[] { "0", "3", "6" })]
	[InlineData("Iterator.range(3, 0, -1)", new[] { "3", "2", "1" })]
	[InlineData("Iterator.range(0, 3, -1)", new string[0])]
	[InlineData("Iterator.range(0, 0.3, 0.1)", new[] { "0", "0.1", "0.2" })]
	[InlineData("Iterator.range(1, 0, -0.25)", new[] { "1", "0.75", "0.5", "0.25" })]
	[InlineData("Iterator.range(0, nan)", new string[0])]
	[InlineData("Iterator.range(nan, 3)", new string[0])]
	[InlineData("Iterator.range('a', 'd')", new[] { "a", "b", "c" })]
	[InlineData("Iterator.range('d', 'a')", new string[0])]
	[InlineData("Iterator.range('a', 'g', 2)", new[] { "a", "c", "e" })]
	[InlineData("Iterator.range('c', 'a', -1)", new[] { "c", "b" })]
	public void Range_StopsBeforeEnd(string range, string[] expected)
	{
		List(range).ShouldPrint(expected);
	}

	[Fact]
	public void Range_FractionalStep_DoesNotDrift()
	{
		Script.RunMain("count Number : 0;\nlast Number : 0;\nfor (value Number in Iterator.range(0, 1, 0.1)) { count : count + 1; last : value; }\nConsole.write(count);\nConsole.write(last);").ShouldPrint("10", "0.9");
	}

	[Theory]
	[InlineData("Iterator.range(0, 5, 0)", "Argument 'step' must be a finite number other than 0")]
	[InlineData("Iterator.range(0, 5, nan)", "Argument 'step' must be a finite number other than 0")]
	[InlineData("Iterator.range(0, 5, infinity)", "Argument 'step' must be a finite number other than 0")]
	[InlineData("Iterator.range('a', 'c', 0)", "Argument 'step' must be a finite number other than 0")]
	[InlineData("Iterator.range('a', 'e', 1.5)", "Argument 'step' must be a whole number")]
	[InlineData("Iterator.range('a', 5)", "No overload for 'Iterator.range' matches arguments (Character, Number)")]
	[InlineData("Iterator.range()", "No overload for 'Iterator.range' matches arguments ()")]
	public void Range_Wrong_IsRefused(string range, string message)
	{
		List(range).ShouldFail(message);
	}

	[Fact]
	public void Range_IsBuiltIn()
	{
		Script.Run("Developer() { static main() Null { for (x Number in Iterator.range(1)) { } } }").ShouldPrint();
	}
}
