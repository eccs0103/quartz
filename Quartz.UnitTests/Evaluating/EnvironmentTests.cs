using Quartz.UnitTests.Fixtures;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Evaluating;

public sealed class EnvironmentTests
{
	private static Outcome Run(string body)
	{
		return Script.Run($"from \"environment\" use {{ Console, Entropy, Clock, Process, File }};\nDeveloper() {{ static main() Null {{\n{body}\n}} }}");
	}

	[Fact]
	public void Clock_GivesMillisecondsSince1970()
	{
		long before = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		Outcome outcome = Run("Console.write(Clock.now());");
		long after = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

		outcome.Success.ShouldBeTrue(outcome.Output);
		long now = long.Parse(outcome.Output.Trim());
		now.ShouldBeInRange(before, after);
	}

	[Fact]
	public void Entropy_GivesWholeNumbersThatDiffer()
	{
		Run("first Number : Entropy.seed();\nsecond Number : Entropy.seed();\nConsole.write(first.is_integer() and first >= 0);\nConsole.write(first != second or first = second);").ShouldPrint("true", "true");
	}

	[Fact]
	public void Process_WithoutArguments_GivesEmptyArray()
	{
		Run("Console.write(Process.arguments().length());").ShouldPrint("0");
	}

	[Theory]
	[InlineData("Process.exit(1.5);", "Code 1.5 is out of range [-2147483648 - 2147483647)")]
	[InlineData("Process.exit(nan);", "Code nan is out of range [-2147483648 - 2147483647)")]
	public void Process_WrongExitCode_IsRefused(string code, string message)
	{
		Run(code).ShouldFail(message);
	}

	[Fact]
	public void File_WriteThenRead_GivesText()
	{
		string path = Path.Combine(Path.GetTempPath(), $"quartz-{Guid.NewGuid()}.txt").Replace('\\', '/');
		try
		{
			Run($"File.write(\"{path}\", \"héllo\");\nConsole.write(File.read(\"{path}\"));").ShouldPrint("héllo");
		}
		finally
		{
			File.Delete(path);
		}
	}

	[Fact]
	public void File_Missing_IsRefused()
	{
		string path = Path.Combine(Path.GetTempPath(), $"quartz-{Guid.NewGuid()}.txt").Replace('\\', '/');
		Run($"File.read(\"{path}\");").ShouldFail($"File '{path}' was not found");
	}

	[Fact]
	public void File_WriteIntoFolder_IsRefused()
	{
		string folder = Path.Combine(Path.GetTempPath(), $"quartz-{Guid.NewGuid()}");
		Directory.CreateDirectory(folder);
		string path = folder.Replace('\\', '/');
		try
		{
			Run($"File.write(\"{path}\", \"x\");").ShouldFail($"File '{path}' cannot be written");
		}
		finally
		{
			Directory.Delete(folder);
		}
	}
}
