using Quartz.Shared.Helpers;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Helpers;

public sealed class PositionTests
{
	[Fact]
	public void ToString_CountsFromOne()
	{
		new Position(4, 2).ToString().ShouldBe("line 3 column 5");
	}

	[Fact]
	public void Zero_IsFirstLineFirstColumn()
	{
		Position.Zero.ToString().ShouldBe("line 1 column 1");
	}

	[Fact]
	public void ShiftRight_MakesRangeBetweenPositions()
	{
		Position begin = new(1, 2);
		Position end = new(3, 4);

		Range<Position> range = begin >> end;

		range.Begin.ShouldBeSameAs(begin);
		range.End.ShouldBeSameAs(end);
	}

	[Fact]
	public void Complement_MakesRangeOfOnePosition()
	{
		Position position = new(7, 8);

		Range<Position> range = ~position;

		range.Begin.ShouldBeSameAs(position);
		range.End.ShouldBeSameAs(position);
	}
}
