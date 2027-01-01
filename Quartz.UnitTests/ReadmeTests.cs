using System.Text.RegularExpressions;
using Quartz.UnitTests.Fixtures;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests;

public sealed class ReadmeTests
{
	private static string Example(int number)
	{
		string readme = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "README.md"));
		MatchCollection blocks = Regex.Matches(readme, "```quartz\r?\n(.*?)```", RegexOptions.Singleline);
		return blocks[number - 1].Groups[1].Value;
	}

	[Theory]
	[InlineData(1, new[] { "Hello, world!" })]
	[InlineData(2, new[] { "Coffee", "true", "5", "null" })]
	[InlineData(3, new[] { "Hello Ada, you have 3 new messages" })]
	[InlineData(4, new[] { "It's a pleasant day." })]
	[InlineData(5, new[] { "8", "Day 1", "Day 2", "Day 3" })]
	[InlineData(6, new[] { "77", "212" })]
	[InlineData(7, new[] { "Monday", "[8, 8, 7]" })]
	[InlineData(8, new[] { "150" })]
	[InlineData(9, new[] { "$4.50", "9" })]
	[InlineData(10, new[] { "4.5 -> 5", "draft -> published" })]
	[InlineData(12, new[] { "1. Linus: 95", "2. Grace: 85", "3. Ada: 70" })]
	public void Example_PrintsWhatItPromises(int number, string[] lines)
	{
		Script.Run(Example(number)).ShouldPrint(lines);
	}

	[Fact]
	public void Example_Errors_StopsWithItsMessage()
	{
		Script.Run(Example(11)).ShouldFail("A discount of 150% is too big", 3, 22);
	}

	[Fact]
	public void Readme_HasTwelveExamples()
	{
		Should.Throw<ArgumentOutOfRangeException>(() => Example(13));
		Example(12).ShouldNotBeEmpty();
	}
}
