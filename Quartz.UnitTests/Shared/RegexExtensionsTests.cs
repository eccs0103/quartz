using System.Text.RegularExpressions;
using Quartz.Shared.Extensions;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Shared;

public sealed class RegexExtensionsTests
{
	[Fact]
	public void Deconstruct_GivesValueAndLength()
	{
		(string value, int length) = Regex.Match("abc123", "[0-9]+");

		value.ShouldBe("123");
		length.ShouldBe(3);
	}
}
