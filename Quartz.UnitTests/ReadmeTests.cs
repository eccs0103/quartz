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
	[InlineData(2, new[] { "Hello from a variable", "null", "1.1" })]
	[InlineData(3, new[] { "Full name: John Doe", "John has 8 characters" })]
	[InlineData(4, new[] { "It's a pleasant day." })]
	[InlineData(5, new[] { "1", "2", "3", "4", "5", "Sum of 1 to 10 is: 55" })]
	[InlineData(6, new[] { "Hello, Alice!", "5 + 3 = 8" })]
	[InlineData(7, new[] { "Element at index 2: 30", "New element at index 2: 35" })]
	[InlineData(8, new[] { "[8, 15, 32, 4, 0, -5]", "[-5, 0, 4, 8, 15, 32]" })]
	public void Example_PrintsWhatItPromises(int number, string[] lines)
	{
		Script.Run(Example(number)).ShouldPrint(lines);
	}

	[Fact]
	public void Example_StandardLibrary_PrintsWhatItPromises()
	{
		Outcome outcome = Script.Run(Example(9));

		outcome.Success.ShouldBeTrue(outcome.Output);
		string[] lines = outcome.Output.TrimEnd('\n').Split('\n');
		lines.Length.ShouldBe(8);
		lines.Take(7).ShouldBe(["ADA | LINUS | GRACE", "[-5, 0, 4, 8, 15, 32]", "9.00", "5", "null", "1.414", "true"]);
		new[] { "1", "2", "3", "4", "5", "6" }.ShouldContain(lines[lines.Length - 1]);
	}

	[Fact]
	public void Readme_HasNineExamples()
	{
		Should.Throw<ArgumentOutOfRangeException>(() => Example(10));
		Example(9).ShouldNotBeEmpty();
	}
}
