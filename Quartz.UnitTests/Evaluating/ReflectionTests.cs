using Quartz.Application.Evaluating;
using Quartz.Application.Lexing;
using Quartz.Application.Parsing;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class ReflectionTests
{
	private static IEnumerable<Header> Generate()
	{
		return Reflection.Generate(new Runtime(new Lexer(), new Parser()));
	}

	[Fact]
	public void Generate_OneFilePerModule()
	{
		Generate().Select(header => header.Name).ShouldBe(["global.header.qrz", "environment.header.qrz", "generators.header.qrz", "containers.header.qrz"]);
	}

	[Theory]
	[InlineData("global.header.qrz")]
	[InlineData("environment.header.qrz")]
	[InlineData("generators.header.qrz")]
	[InlineData("containers.header.qrz")]
	public void Generate_MatchesSnapshot(string name)
	{
		string expected = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Evaluating", "Headers", name)).ReplaceLineEndings("\n");

		Generate().Single(header => header.Name == name).Content.ShouldBe(expected);
	}

	[Fact]
	public void Generate_HeadersAreQuartzTokens()
	{
		Lexer lexer = new();

		foreach ((string _, string content) in Generate()) lexer.Tokenize(content).ShouldNotBeEmpty();
	}

	[Fact]
	public void Generate_EndsWithOneLineBreak()
	{
		foreach ((string _, string content) in Generate())
		{
			content.ShouldEndWith("}\n");
			content.ShouldNotContain("\r");
		}
	}
}
