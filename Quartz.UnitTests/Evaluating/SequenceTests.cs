using Quartz.Domain.Evaluating;
using Quartz.UnitTests.Fixtures;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class SequenceTests
{
	[Fact]
	public void ReadRest_Streams()
	{
		Sequence sequence = new(Enumerable.InfiniteSequence(0L, 1L).Select(count => new Value<double>(Tag.Number, count)));
		sequence.ReadRest().Take(3).Count().ShouldBe(3);
	}

	[Fact]
	public void NextAndCurrent_WalkTheSequence()
	{
		Script.RunMain("items Sequence<Number> : Iterator.range(1, 4);\nwhile (items.next()) Console.write(items.current());").ShouldPrint("1", "2", "3");
	}

	[Fact]
	public void Next_AfterEnd_StaysFalse()
	{
		Script.RunMain("items Sequence<Number> : Iterator.range(1);\nConsole.write(items.next());\nConsole.write(items.next());\nConsole.write(items.next());").ShouldPrint("true", "false", "false");
	}

	[Theory]
	[InlineData("items Sequence<Number> : Iterator.range(1);\nConsole.write(items.current());")]
	[InlineData("items Sequence<Number> : Iterator.range(1);\nitems.next();\nitems.next();\nConsole.write(items.current());")]
	[InlineData("items Sequence<Number> : Iterator.range(0);\nitems.next();\nConsole.write(items.current());")]
	[InlineData("items Sequence<Number> : Random.shared().range(0, 2);\nConsole.write(items.current());")]
	[InlineData("items Sequence<Number> : Random.shared().range(0, 1);\nitems.next();\nitems.next();\nConsole.write(items.current());")]
	public void Current_WithoutValue_IsRefused(string code)
	{
		Script.RunMain(code).ShouldFail("Sequence has no current value: call next() first");
	}

	[Fact]
	public void Sequence_IsUsedUp()
	{
		Script.RunMain("items Sequence<Number> : Iterator.range(3);\nfor (item Number in items) Console.write(item);\nfor (item Number in items) Console.write(item);").ShouldPrint("0", "1", "2");
	}

	[Fact]
	public void Sequence_PrintsAsInstance()
	{
		Script.Write("Iterator.range(3)").ShouldPrint("[instance Sequence<Number>]");
	}

	[Fact]
	public void Sequence_HasNoIndex()
	{
		Script.Write("Iterator.range(3)[0]").ShouldFail("No overload for 'Sequence<Number>.[]' matches arguments (Number)");
	}

	[Fact]
	public void Sequence_OfCharacters_IsNotSequenceOfNumbers()
	{
		Script.RunMain("letters Sequence<Character> : Iterator.range(1);").ShouldFail("Expected type 'Sequence<Character>', but got 'Sequence<Number>'", 3, 31);
	}

	[Fact]
	public void Sequence_ExtendedByScript_IsWalked()
	{
		Script.Run("from \"environment\" use { Console };\nCountdown(start Number) from Sequence<Number>() {\n_current Number : start + 1;\nstatic of(start Number) Countdown return this(start);\nnext() Boolean {\nthis._current : this._current - 1;\nreturn this._current > 0;\n}\ncurrent() Number return this._current;\n}\nDeveloper() {\nstatic main() Null {\nfor (value Number in Countdown.of(3)) Console.write(value);\nvalues Sequence<Number> : Countdown.of(1);\nfor (value Number in values) Console.write(value);\n}\n}").ShouldPrint("3", "2", "1", "1");
	}
}
