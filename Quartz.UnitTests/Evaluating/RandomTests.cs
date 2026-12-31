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
		Script.RunMain("seen MutableArray<Boolean> : MutableArray<Boolean>.filled(3, false);\nfor (round Number in Iterator.range(500)) seen[Random.shared().integer(2)] : true;\nConsole.write(seen);").ShouldPrint("[true, true, true]");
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
		Script.RunMain("values MutableArray<Boolean> : MutableArray<Boolean>.filled(5, false);\ncount Number : 0;\nfor (number Number in Random.shared().range(0, 5)) { values[number] : true; count : count + 1; }\nConsole.write(values);\nConsole.write(count);").ShouldPrint("[true, true, true, true, true]", "5");
	}

	[Fact]
	public void Range_Empty_GivesNothing()
	{
		Script.Write("Random.shared().range(5, 5).next()").ShouldPrint("false");
	}

	[Theory]
	[InlineData("MutableArray<Number>", "[0, 1, 2, 3, 4]", "values.contains(0) and values.contains(4)", "true")]
	[InlineData("MutableArray<Boolean>", "[true, false]", "values.contains(true) and values.contains(false)", "true")]
	[InlineData("MutableArray<Character>", "['a', 'b']", "values.contains('a') and values.contains('b')", "true")]
	[InlineData("MutableArray<String>", "[\"a\", \"b\"]", "values.contains(\"a\") and values.contains(\"b\")", "true")]
	public void Shuffle_KeepsElements(string type, string literal, string check, string expected)
	{
		Script.RunMain($"values {type} : {type}.copy({literal});\nRandom.shared().shuffle(values);\nConsole.write({check});\nConsole.write(values.length());").ShouldPrint(expected, literal.Split(',').Length.ToString());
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
	[InlineData("Random.shared().item([])", "No overload for 'Random.item' matches arguments (Array<Any>)")]
	[InlineData("Random.shared().shuffle(\"abc\")", "No overload for 'Random.shuffle' matches arguments (String)")]
	[InlineData("Random.shared().shuffle([[1]])", "No overload for 'Random.shuffle' matches arguments (Array<Array<Number>>)")]
	public void Wrong_IsRefused(string expression, string message)
	{
		Script.Write(expression).ShouldFailCalledFrom(message, 3, 15);
	}

	[Theory]
	[InlineData("Random.shared() = Random.shared()", "true")]
	[InlineData("Random.shared()", "[instance Random]")]
	public void Shared_IsOneValue(string expression, string expected)
	{
		Script.Write(expression).ShouldPrint(expected);
	}

	[Theory]
	[InlineData("Random.number()", "No overload for 'Random.number' matches arguments ()")]
	[InlineData("Random.item(\"ab\")", "No overload for 'Random.item' matches arguments (String)")]
	public void Type_HasNoRandomValues(string expression, string message)
	{
		Script.Write(expression).ShouldFail(message, 3, 15);
	}

	[Fact]
	public void Seed_SameSeed_GivesSameNumbers()
	{
		Script.RunMain("first Random : Random.new(42);\nsecond Random : Random.new(42);\nsame Boolean : true;\nfor (round Number in Iterator.range(100)) if (first.number() != second.number()) same : false;\nConsole.write(same);").ShouldPrint("true");
	}

	[Fact]
	public void Seed_OtherSeed_GivesOtherNumbers()
	{
		Script.Write("Random.new(1).number() = Random.new(2).number()").ShouldPrint("false");
	}

	[Fact]
	public void Seed_NegativeSeed_GivesOtherNumbers()
	{
		Script.Write("Random.new(1).number() = Random.new(-1).number()").ShouldPrint("false");
	}

	[Fact]
	public void Seed_NearSeeds_GiveBothBooleans()
	{
		Script.RunMain("count Number : 0;\nfor (seed Number in Iterator.range(100)) if (Random.new(seed).boolean()) count : count + 1;\nConsole.write(count > 25 and count < 75);").ShouldPrint("true");
	}

	[Fact]
	public void Seed_Fraction_IsRefused()
	{
		Script.Write("Random.new(1.5)").ShouldFailCalledFrom("Argument 'seed' must be a whole number", 3, 15);
	}

	[Theory]
	[InlineData("Random.shared().range(3, 3)", "0")]
	[InlineData("Random.shared().range(5, 2)", "0")]
	[InlineData("Random.shared().range(0, 1)", "1")]
	[InlineData("Random.shared().range(0.5, 3)", "3")]
	public void Range_GivesEveryNumberOfTheRange(string expression, string count)
	{
		Script.RunMain($"count Number : 0;\nfor (number Number in {expression}) count : count + 1;\nConsole.write(count);").ShouldPrint(count);
	}

	[Fact]
	public void Range_IsASequence()
	{
		Script.RunMain("values Sequence<Number> : Random.shared().range(0, 3);\nsum Number : 0;\nfor (value Number in values) sum : sum + value;\nConsole.write(sum);").ShouldPrint("3");
	}
}
