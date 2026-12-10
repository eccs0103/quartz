using Quartz.UnitTests.Fixtures;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class RandomTests
{
	private static void ShouldHold(string condition)
	{
		Script.Main($"inside Boolean : true;\nfor (round Number in Iterator.range(2000)) if (!({condition})) inside : false;\nConsole.write(inside);").ShouldPrint("true");
	}

	[Theory]
	[InlineData("Random.number() >= 0 and Random.number() < 1")]
	[InlineData("Random.number(5) >= 0 and Random.number(5) < 5")]
	[InlineData("Random.number(2, 5) >= 2 and Random.number(2, 5) < 5")]
	[InlineData("Random.number(3, 3) = 3")]
	[InlineData("Random.integer().is_integer()")]
	[InlineData("Random.integer(6) >= 0 and Random.integer(6) <= 6 and Random.integer(6).is_integer()")]
	[InlineData("Random.integer(1, 6) >= 1 and Random.integer(1, 6) <= 6 and Random.integer(1, 6).is_integer()")]
	[InlineData("Random.integer(-3, -1) >= -3 and Random.integer(-3, -1) <= -1")]
	[InlineData("Random.integer(4, 4) = 4")]
	[InlineData("Random.integer(0) = 0")]
	[InlineData("Random.character('a', 'c') >= 'a' and Random.character('a', 'c') <= 'c'")]
	[InlineData("Random.character('q', 'q') = 'q'")]
	[InlineData("Random.boolean(1)")]
	[InlineData("!Random.boolean(0)")]
	[InlineData("Random.boolean() or true")]
	[InlineData("\"ab\".contains(Random.item(\"ab\"))")]
	[InlineData("[1, 2].contains(Random.item([1, 2]))")]
	public void Value_StaysInBounds(string condition)
	{
		ShouldHold(condition);
	}

	[Fact]
	public void Values_ReachEveryInteger()
	{
		Script.Main("seen Array<Boolean> : [false, false, false];\nfor (round Number in Iterator.range(500)) seen[Random.integer(2)] : true;\nConsole.write(seen);").ShouldPrint("[true, true, true]");
	}

	[Theory]
	[InlineData("Random.item([7])", "7")]
	[InlineData("Random.item([\"only\"])", "only")]
	[InlineData("Random.item(['z'])", "z")]
	[InlineData("Random.item([true])", "true")]
	[InlineData("Random.item(\"q\")", "q")]
	public void Item_OfOne_IsIt(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Fact]
	public void Range_GivesEveryNumberOnce()
	{
		Script.Main("values Array<Boolean> : [false, false, false, false, false];\ncount Number : 0;\nfor (number Number in Random.range(0, 5)) { values[number] : true; count : count + 1; }\nConsole.write(values);\nConsole.write(count);").ShouldPrint("[true, true, true, true, true]", "5");
	}

	[Fact]
	public void Range_Empty_GivesNothing()
	{
		Script.Write("Math.sum(Random.range(5, 5))").ShouldPrint("0");
	}

	[Theory]
	[InlineData("Array<Number>", "[0, 1, 2, 3, 4]", "Math.sum(values)", "10")]
	[InlineData("Array<Boolean>", "[true, false]", "values.contains(true) and values.contains(false)", "true")]
	[InlineData("Array<Character>", "['a', 'b']", "values.contains('a') and values.contains('b')", "true")]
	[InlineData("Array<String>", "[\"a\", \"b\"]", "values.contains(\"a\") and values.contains(\"b\")", "true")]
	public void Shuffle_KeepsElements(string type, string literal, string check, string expected)
	{
		Script.Main($"values {type} : {literal};\nRandom.shuffle(values);\nConsole.write({check});\nConsole.write(values.length());").ShouldPrint(expected, literal.Split(',').Length.ToString());
	}

	[Theory]
	[InlineData("Random.boolean(1.5)", "Argument 'factor' must be between 0 and 1")]
	[InlineData("Random.boolean(-0.1)", "Argument 'factor' must be between 0 and 1")]
	[InlineData("Random.boolean(nan)", "Argument 'factor' must be between 0 and 1")]
	[InlineData("Random.number(-1)", "Argument 'maximum' must not be less than 0")]
	[InlineData("Random.number(nan)", "Argument 'maximum' must not be less than 0")]
	[InlineData("Random.number(5, 2)", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("Random.integer(-1)", "Argument 'maximum' must not be less than 0")]
	[InlineData("Random.integer(2.5)", "Argument 'maximum' must be a whole number")]
	[InlineData("Random.integer(5, 3)", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("Random.integer(0.5, 3)", "Argument 'minimum' must be a whole number")]
	[InlineData("Random.character('c', 'a')", "Argument 'maximum' must not be less than 'minimum'")]
	[InlineData("Random.item(\"\")", "Argument 'text' must not be empty")]
	[InlineData("Random.item([0].slice(1))", "Argument 'values' must not be empty")]
	[InlineData("Random.item([])", "No overload for 'item' matches arguments (Type, Array<Any>)")]
	[InlineData("Random.shuffle(\"abc\")", "No overload for 'shuffle' matches arguments (Type, String)")]
	[InlineData("Random.shuffle([[1]])", "No overload for 'shuffle' matches arguments (Type, Array<Array<Number>>)")]
	public void Wrong_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 15);
	}
}
