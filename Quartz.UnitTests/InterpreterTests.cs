using Quartz.Application;
using Quartz.UnitTests.Fixtures;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests;

public sealed class InterpreterTests
{
	private static (bool Success, string Output) Capture(Func<bool> action, string input)
	{
		TextWriter output = Console.Out;
		TextReader reader = Console.In;
		using StringWriter writer = new();
		Console.SetOut(writer);
		Console.SetIn(new StringReader(input));
		try
		{
			bool success = action.Invoke();
			return (success, writer.ToString().ReplaceLineEndings("\n"));
		}
		finally
		{
			Console.SetOut(output);
			Console.SetIn(reader);
		}
	}

	private static string CreateFolder()
	{
		string folder = Path.Combine(Path.GetTempPath(), $"quartz-{Guid.NewGuid()}");
		Directory.CreateDirectory(folder);
		return folder;
	}

	[Fact]
	public void Run_Success_GivesTrue()
	{
		Script.Run("Developer() { static main() Null { } }").ShouldPrint();
	}

	[Fact]
	public void Run_Issue_PrintsMessageAndGivesFalse()
	{
		Script.Run("Developer() { static main() Null { $ } }").ShouldFail("Unexpected character '$'", 1, 36);
	}

	[Fact]
	public void Run_OutputBeforeIssue_IsKept()
	{
		Script.Run("from \"environment\" use { Console };\nDeveloper() { static main() Null { Console.write(1); Console.write(missing); } }").Output.ShouldBe("1\nError: Symbol 'missing' not found\n    at script.qrz, Developer.main (line 2 column 68)\n");
	}

	[Fact]
	public void Run_WithLogging_Runs()
	{
		Interpreter interpreter = new(new Interpreter.Options(true, true), []);

		(bool success, string _) = Capture(() => interpreter.Run("Developer() { static main() Null { } }", "script.qrz"), string.Empty);

		success.ShouldBeTrue();
	}

	[Fact]
	public void RunScriptMode_File_RunsIt()
	{
		string folder = CreateFolder();
		try
		{
			string path = Path.Combine(folder, "script.qrz");
			File.WriteAllText(path, "from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(\"from file\"); }");

			Capture(() => new Interpreter([]).RunScriptMode(path), string.Empty).ShouldBe((true, "from file\n"));
		}
		finally
		{
			Directory.Delete(folder, true);
		}
	}

	[Fact]
	public void RunScriptMode_FailingScript_GivesFalse()
	{
		string folder = CreateFolder();
		try
		{
			string path = Path.Combine(folder, "script.qrz");
			File.WriteAllText(path, "Developer() { static main() Null return missing(); }");

			Capture(() => new Interpreter([]).RunScriptMode(path), string.Empty).ShouldBe((false, $"Error: Type 'missing' not found\n    at {path}, Developer.main (line 1 column 41)\n"));
		}
		finally
		{
			Directory.Delete(folder, true);
		}
	}

	[Fact]
	public void RunScriptMode_MissingFile_ReportsOnce()
	{
		string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.qrz");

		(bool success, string output) = Capture(() => new Interpreter([]).RunScriptMode(path), string.Empty);

		success.ShouldBeFalse();
		output.ShouldStartWith($"Unable to read code at '{path}': ");
		output.TrimEnd('\n').ShouldNotContain("\n");
	}

	[Fact]
	public void RunInteractiveMode_RunsEachProgram()
	{
		string input = "from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(1); }\n\nDeveloper() { static main() Null return Console.write(2); }\n\nfrom \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(3); }\n";

		(bool _, string output) = Capture(() =>
		{
			new Interpreter([]).RunInteractiveMode();
			return true;
		}, input);

		output.ShouldBe("1\nError: Symbol 'Console' not found\n    at prompt, Developer.main (line 1 column 41)\n3\n");
	}

	[Fact]
	public void RunInteractiveMode_ProgramReadsFollowingLines()
	{
		string input = "from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(Console.read()); }\n";

		(bool _, string output) = Capture(() =>
		{
			new Interpreter([]).RunInteractiveMode();
			return true;
		}, input);

		output.ShouldBe("Error: No input left to read\n    at prompt, Developer.main (line 2 column 55)\n");
	}

	[Fact]
	public void WriteHeader_WritesFilesIntoCurrentFolder()
	{
		string folder = CreateFolder();
		string current = Directory.GetCurrentDirectory();
		try
		{
			Directory.SetCurrentDirectory(folder);

			(bool success, string output) = Capture(() => new Interpreter([]).WriteHeader(), string.Empty);

			success.ShouldBeTrue();
			output.ShouldBe($"{Path.Combine(folder, "global.header.qrz")}\n{Path.Combine(folder, "environment.header.qrz")}\n{Path.Combine(folder, "generators.header.qrz")}\n{Path.Combine(folder, "containers.header.qrz")}\n");
			File.ReadAllText(Path.Combine(folder, "global.header.qrz")).ShouldStartWith("Any() {\n");
		}
		finally
		{
			Directory.SetCurrentDirectory(current);
			Directory.Delete(folder, true);
		}
	}

	[Fact]
	public void WriteHeader_Blocked_ReportsAndGivesFalse()
	{
		string folder = CreateFolder();
		string current = Directory.GetCurrentDirectory();
		try
		{
			Directory.CreateDirectory(Path.Combine(folder, "global.header.qrz"));
			Directory.SetCurrentDirectory(folder);

			(bool success, string output) = Capture(() => new Interpreter([]).WriteHeader(), string.Empty);

			success.ShouldBeFalse();
			output.ShouldStartWith("Unable to write headers: ");
		}
		finally
		{
			Directory.SetCurrentDirectory(current);
			Directory.Delete(folder, true);
		}
	}
}
