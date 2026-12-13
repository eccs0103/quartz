using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class RandomTests
{
	private static void ShouldHold(string condition)
	{
		Script.RunMain($"inside Boolean : true;\nfor (round Number in Iterator.range(2000)) if (!({condition})) inside : false;\nConsole.write(inside);").ShouldPrint("true");
	}

	[Theory]
	[InlineData("Random.shared().number() >= 0 and Random.shared().number() < 1")]
	[InlineData("Random.shared().number(5) >= 0 and Random.shared().number(5) < 5")]
	[InlineData("Random.shared().number(2, 5) >= 2 and Random.shared().number(2, 5) < 5")]
	[InlineData("Random.shared().number(3, 3) = 3")]
	[InlineData("Random.shared().integer().is_integer()")]
	[InlineData("Random.shared().integer(6) >= 0 and Random.shared().integer(6) <= 6 and Random.shared().integer(6).is_integer()")]
	[InlineData("Random.shared().integer(1, 6) >= 1 and Random.shared().integer(1, 6) <= 6 and Random.shared().integer(1, 6).is_integer()")]
	[InlineData("Random.shared().integer(-3, -1) >= -3 and Random.shared().integer(-3, -1) <= -1")]
	[InlineData("Random.shared().integer(4, 4) = 4")]
	[InlineData("Random.shared().integer(0) = 0")]
	[InlineData("Random.shared().character('a', 'c') >= 'a' and Random.shared().character('a', 'c') <= 'c'")]
	[InlineData("Random.shared().character('q', 'q') = 'q'")]
	[InlineData("Random.shared().boolean(1)")]
	[InlineData("!Random.shared().boolean(0)")]
	[InlineData("Random.shared().boolean() or true")]
	[InlineData("\"ab\".contains(Random.shared().item(\"ab\"))")]
	[InlineData("[1, 2].contains(Random.shared().item([1, 2]))")]
	public void Value_StaysInBounds(string condition)
	{
		ShouldHold(condition);
	}

	[Fact]
	public void Values_ReachEveryInteger()
	{
		Script.RunMain("seen Array<Boolean> : [false, false, false];\nfor (round Number in Iterator.range(500)) seen[Random.shared().integer(2)] : true;\nConsole.write(seen);").ShouldPrint("[true, true, true]");
	}

	[Theory]
	[InlineData("Random.shared().item([7])", "7")]
	[InlineData("Random.shared().item([\"only\"])", "only")]
	[InlineData("Random.shared().item(['z'])", "z")]
	[InlineData("Random.shared().item([true])", "true")]
	[InlineData("Random.shared().item(\"q\")", "q")]
	public void Item_OfOne_IsIt(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Fact]
	public void Range_GivesEveryNumberOnce()
	{
		Script.RunMain("values Array<Boolean> : [false, false, false, false, false];\ncount Number : 0;\nfor (number Number in Random.shared().range(0, 5)) { values[number] : true; count : count + 1; }\nConsole.write(values);\nConsole.write(count);").ShouldPrint("[true, true, true, true, true]", "5");
	}

	[Fact]
	public void Range_Empty_GivesNothing()
	{
		Script.Write("Random.shared().range(5, 5).next()").ShouldPrint("false");
	}

	[Theory]
	[InlineData("Array<Number>", "[0, 1, 2, 3, 4]", "values.contains(0) and values.contains(4)", "true")]
	[InlineData("Array<Boolean>", "[true, false]", "values.contains(true) and values.contains(false)", "true")]
	[InlineData("Array<Character>", "['a', 'b']", "values.contains('a') and values.contains('b')", "true")]
	[InlineData("Array<String>", "[\"a\", \"b\"]", "values.contains(\"a\") and values.contains(\"b\")", "true")]
	public void Shuffle_KeepsElements(string type, string literal, string check, string expected)
	{
		Script.RunMain($"values {type} : {literal};\nRandom.shared().shuffle(values);\nConsole.write({check});\nConsole.write(values.length());").ShouldPrint(expected, literal.Split(',').Length.ToString());
	}

	[Theory]
	[InlineData("Random.shared().boolean(1.5)", "Argument 'factor' must be between 0 and 1")]
	[InlineData("Random.shared().boolean(-0.1)", "Argument 'factor' must be between 0 and 1")]
	[InlineData("Random.shared().boolean(nan)", "Argument 'factor' must be between 0 and 1")]
	[InlineData("Random.shared().number(-1)", "Argument 'maximum' must not be less than 0")]
	[InlineData("Random.shared().number(nan)", "Argument 'maximum' must not be less than 0")]
	[InlineData("Random.shared().number(5, 2)", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("Random.shared().integer(-1)", "Argument 'maximum' must not be less than 0")]
	[InlineData("Random.shared().integer(2.5)", "Argument 'maximum' must be a whole number")]
	[InlineData("Random.shared().integer(5, 3)", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("Random.shared().integer(0.5, 3)", "Argument 'minimum' must be a whole number")]
	[InlineData("Random.shared().character('c', 'a')", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("Random.shared().item(\"\")", "Argument 'values' must not be empty")]
	[InlineData("Random.shared().item([0].slice(1))", "Argument 'values' must not be empty")]
	[InlineData("Random.shared().item([])", "No overload for 'item' matches arguments (Random, Array<Any>)")]
	[InlineData("Random.shared().shuffle(\"abc\")", "No overload for 'shuffle' matches arguments (Random, String)")]
	[InlineData("Random.shared().shuffle([[1]])", "No overload for 'shuffle' matches arguments (Random, Array<Array<Number>>)")]
	public void Wrong_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 15);
	}

	[Theory]
	[InlineData("Random.shared() = Random.shared()", "true")]
	[InlineData("Random.shared()", "[instance Random]")]
	public void Shared_IsOneValue(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("Random.number()", "No overload for 'number' matches arguments (Type)")]
	[InlineData("Random.item(\"ab\")", "No overload for 'item' matches arguments (Type, String)")]
	public void Type_HasNoRandomValues(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 15);
	}
}
