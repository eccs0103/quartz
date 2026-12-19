using Quartz.Domain;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class NotationTests
{
	[Fact]
	public void Formats()
	{
		Notation.List([1, 2]).ShouldBe("1, 2");
		Notation.Parameters(["a"]).ShouldBe("(a)");
		Notation.Collection<string>([]).ShouldBe("[]");
	}
}
