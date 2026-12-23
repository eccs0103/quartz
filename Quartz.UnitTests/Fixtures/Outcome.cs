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
		int header = Array.FindLastIndex(lines, line => !line.StartsWith(' '));
		lines[header].ShouldEndWith($": {message}", Case.Sensitive, Output);
	}

	public void ShouldFail(string message, int line, int column)
	{
		Success.ShouldBeFalse(Output);
		string[] lines = Output.TrimEnd('\n').Split('\n');
		int header = Array.FindLastIndex(lines, text => !text.StartsWith(' '));
		lines[header].ShouldEndWith($": {message}", Case.Sensitive, Output);
		lines[header + 1].ShouldEndWith($"(line {line} column {column})", Case.Sensitive, Output);
	}

	public void ShouldFailCalledFrom(string message, int line, int column)
	{
		Success.ShouldBeFalse(Output);
		string[] lines = Output.TrimEnd('\n').Split('\n');
		int header = Array.FindLastIndex(lines, text => !text.StartsWith(' '));
		lines[header].ShouldEndWith($": {message}", Case.Sensitive, Output);
		lines[lines.Length - 1].ShouldEndWith($"(line {line} column {column})", Case.Sensitive, Output);
	}
}
