using Shouldly;

namespace Quartz.UnitTests.Fixtures;

public record Outcome(bool Success, string Output)
{
	public void ShouldPrint(params string[] lines)
	{
		Success.ShouldBeTrue(Output);
		Output.ShouldBe(string.Concat(lines.Select(line => $"{line}\n")));
	}

	public void ShouldFail(string message)
	{
		Success.ShouldBeFalse(Output);
		string[] lines = Output.TrimEnd('\n').Split('\n');
		lines[lines.Length - 1].ShouldStartWith($"{message} at line ");
	}

	public void ShouldFail(string message, int line, int column)
	{
		Success.ShouldBeFalse(Output);
		Output.ShouldEndWith($"{message} at line {line} column {column}\n");
	}
}
