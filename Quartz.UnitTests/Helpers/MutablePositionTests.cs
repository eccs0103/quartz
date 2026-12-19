using Quartz.Shared.Helpers;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Helpers;

public sealed class MutablePositionTests
{
	[Theory]
	[InlineData("abc", 3, 0)]
	[InlineData("a\nb", 1, 1)]
	[InlineData("a\r\nb", 1, 1)]
	[InlineData("a\rb", 1, 1)]
	[InlineData("\r\r", 0, 2)]
	[InlineData("\n\r", 0, 2)]
	[InlineData("\r\n\r\n", 0, 2)]
	[InlineData("\t ", 2, 0)]
	public void Increment_Text_MovesByLineBreaks(string text, int column, int line)
	{
		MutablePosition position = new(Position.Zero);

		position.Increment(text);

		position.Column.ShouldBe((uint) column);
		position.Line.ShouldBe((uint) line);
	}

	[Fact]
	public void Increment_CarriageReturnThenNewLineInSeparateCalls_CountsOneLine()
	{
		MutablePosition position = new(0, 0);

		position.Increment('\r');
		position.Increment('\n');

		position.Line.ShouldBe(1u);
		position.Column.ShouldBe(0u);
	}

	[Fact]
	public void ToString_ShowsCurrentPlace()
	{
		MutablePosition position = new(new Position(2, 5));

		position.Increment("xy");

		position.ToString().ShouldBe("line 6 column 5");
	}

	[Fact]
	public void ToImmutable_CopiesPlace()
	{
		MutablePosition position = new(1, 1);
		position.Increment("\nab");

		Position copy = position.ToImmutable();
		position.Increment('c');

		copy.Column.ShouldBe(2u);
		copy.Line.ShouldBe(2u);
	}
}
