using Quartz.Shared.Helpers;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Helpers;

public sealed class RangeTests
{
	[Fact]
	public void ToString_NamesBothEnds()
	{
		Range<Position> range = new(new Position(0, 0), new Position(2, 1));

		range.ToString().ShouldBe("from line 1 column 1 to line 2 column 3");
	}

	[Fact]
	public void CopyConstructor_KeepsBothEnds()
	{
		Range<int> range = new(3, 9);

		Range<int> copy = new(range);

		copy.Begin.ShouldBe(3);
		copy.End.ShouldBe(9);
	}

	[Fact]
	public void ShiftRight_JoinsFirstBeginWithSecondEnd()
	{
		Range<int> joined = new Range<int>(1, 2) >> new Range<int>(5, 8);

		joined.Begin.ShouldBe(1);
		joined.End.ShouldBe(8);
	}
}
