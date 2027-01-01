using System.Net;
using System.Net.Sockets;
using System.Text;
using Quartz.FunctionalTests.Fixtures;
using Shouldly;
using Xunit;

namespace Quartz.FunctionalTests;

public sealed class ProgramTests : IDisposable
{
	private string Folder { get; } = Path.Combine(Path.GetTempPath(), $"quartz-{Guid.NewGuid()}");

	public ProgramTests()
	{
		Directory.CreateDirectory(Folder);
	}

	public void Dispose()
	{
		Directory.Delete(Folder, true);
	}

	private string Save(string code)
	{
		string path = Path.Combine(Folder, "script.qrz");
		File.WriteAllText(path, code, new UTF8Encoding(false));
		return path;
	}

	[Fact]
	public void Prompt_RunsEachProgramEndedByEmptyLine()
	{
		Run run = Command.Start([], "from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(1); }\n\nDeveloper() { static main() Null return missing(); }\n\nfrom \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(3); }", Folder);

		run.Exit.ShouldBe(0);
		run.Output.ShouldBe("1\nError: Type 'missing' not found\n    at prompt, Developer.main (line 1 column 41)\n3\n");
	}

	[Fact]
	public void Prompt_NoInput_EndsQuietly()
	{
		Run run = Command.Start([], string.Empty, Folder);

		run.Exit.ShouldBe(0);
		run.Output.ShouldBeEmpty();
		run.Error.ShouldBeEmpty();
	}

	[Fact]
	public void Path_File_RunsMain()
	{
		Run run = Command.Start(["--path", Save("from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(\"from file\"); }")], string.Empty, Folder);

		run.Exit.ShouldBe(0);
		run.Output.ShouldBe("from file\n");
	}

	[Fact]
	public void Path_RelativeFile_IsReadFromCurrentFolder()
	{
		Save("from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(\"relative\"); }");

		Command.Start(["--path", "script.qrz"], string.Empty, Folder).Output.ShouldBe("relative\n");
	}

	[Fact]
	public void Path_ReadsInput()
	{
		Run run = Command.Start(["--path", Save("from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(\"Hi {Console.read()}\"); }")], "Ada\n", Folder);

		run.Output.ShouldBe("Hi Ada\n");
	}

	[Fact]
	public void Path_FailingScript_ExitsWithOne()
	{
		string path = Save("Developer() { static main() Null return missing(); }");
		Run run = Command.Start(["--path", path], string.Empty, Folder);

		run.Exit.ShouldBe(1);
		run.Output.ShouldBe($"Error: Type 'missing' not found\n    at {path}, Developer.main (line 1 column 41)\n");
	}

	[Fact]
	public void Path_MissingFile_ExitsWithOne()
	{
		string path = Path.Combine(Folder, "missing.qrz");

		Run run = Command.Start(["--path", path], string.Empty, Folder);

		run.Exit.ShouldBe(1);
		run.Output.ShouldStartWith($"Unable to read code at '{path}': ");
	}

	[Fact]
	public void Path_WebAddress_RunsMain()
	{
		TcpListener probe = new(IPAddress.Loopback, 0);
		probe.Start();
		if (!(probe.LocalEndpoint is IPEndPoint endpoint)) throw new InvalidOperationException("IP endpoint expected.");
		int port = endpoint.Port;
		probe.Stop();
		using HttpListener listener = new();
		listener.Prefixes.Add($"http://localhost:{port}/");
		listener.Start();
		Task serving = Task.Run(async () =>
		{
			HttpListenerContext context = await listener.GetContextAsync();
			byte[] body = Encoding.UTF8.GetBytes("from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(\"from web\"); }");
			await context.Response.OutputStream.WriteAsync(body);
			context.Response.Close();
		});

		Run run = Command.Start(["--path", $"http://localhost:{port}/script.qrz"], string.Empty, Folder);

		serving.Wait();
		run.Exit.ShouldBe(0);
		run.Output.ShouldBe("from web\n");
	}

	[Fact]
	public void Header_WritesOneFilePerModuleIntoCurrentFolder()
	{
		Run run = Command.Start(["--header"], string.Empty, Folder);

		run.Exit.ShouldBe(0);
		run.Output.ShouldBe($"{Path.Combine(Folder, "global.header.qrz")}\n{Path.Combine(Folder, "environment.header.qrz")}\n{Path.Combine(Folder, "generators.header.qrz")}\n{Path.Combine(Folder, "containers.header.qrz")}\n");
		File.ReadAllText(Path.Combine(Folder, "environment.header.qrz")).ShouldStartWith("Console() from Any() {\n");
	}

	[Fact]
	public void Header_CannotWrite_ExitsWithOne()
	{
		Directory.CreateDirectory(Path.Combine(Folder, "global.header.qrz"));

		Run run = Command.Start(["--header"], string.Empty, Folder);

		run.Exit.ShouldBe(1);
		run.Output.ShouldStartWith("Unable to write headers: ");
	}

	[Theory]
	[InlineData(new[] { "--path" }, "--path")]
	[InlineData(new[] { "--header", "x" }, "--header, x")]
	[InlineData(new[] { "script.qrz" }, "script.qrz")]
	[InlineData(new[] { "--PATH", "a" }, "--PATH, a")]
	[InlineData(new[] { "--help" }, "--help")]
	[InlineData(new[] { "" }, "")]
	public void OtherCall_IsRefusedWithOverloads(string[] arguments, string listed)
	{
		Run run = Command.Start(arguments, string.Empty, Folder);

		run.Exit.ShouldBe(1);
		run.Output.ShouldBeEmpty();
		run.Error.ShouldBe($"No overload of quartz takes ({listed}). Use one of:\n\tquartz\n\tquartz --path <path> [arguments…]\n\tquartz --header\n");
	}

	[Fact]
	public void Output_IsUtf8WithoutMark()
	{
		Run run = Command.Start(["--path", Save("from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(\"héllo ✓\"); }")], string.Empty, Folder);

		run.Bytes.ShouldBe(Encoding.UTF8.GetBytes($"héllo ✓{Environment.NewLine}"));
	}

	[Fact]
	public void Input_IsUtf8()
	{
		Run run = Command.Start(["--path", Save("from \"environment\" use { Console };\nDeveloper() { static main() Null return Console.write(Console.read().length()); }")], "✓é\n", Folder);

		run.Output.ShouldBe("2\n");
	}

	[Fact]
	public void DeepRecursion_IsReportedNotCrash()
	{
		string path = Save("Developer() {\nstatic down(n Number) Number return this.down(n + 1);\nstatic main() Null return this.down(0);\n}");
		Run run = Command.Start(["--path", path], string.Empty, Folder);

		run.Exit.ShouldBe(1);
		run.Output.ShouldStartWith($"Error: Call stack is too deep\n    at {path}, Developer.down (line 2 column 37)\n    [previous line repeated ");
		run.Output.ShouldEndWith($" more times]\n    at {path}, Developer.main (line 3 column 27)\n");
	}

	[Fact]
	public void Path_WithArguments_GivesThemToProcess()
	{
		Run run = Command.Start(["--path", Save("from \"environment\" use { Console, Process };\nDeveloper() { static main() Null return Console.write(Process.arguments()); }"), "a", "b c"], string.Empty, Folder);

		run.Exit.ShouldBe(0);
		run.Output.ShouldBe("[a, b c]\n");
	}

	[Fact]
	public void Exit_EndsWithItsCode()
	{
		Run run = Command.Start(["--path", Save("from \"environment\" use { Console, Process };\nDeveloper() { static main() Null { Console.write(\"before\"); Process.exit(3); Console.write(\"after\"); } }")], string.Empty, Folder);

		run.Exit.ShouldBe(3);
		run.Output.ShouldBe("before\n");
	}

	// Compiled scripts find members of Quartz.Domain by name, and trimming removes the ones it does not see used.
	[Fact]
	public void Publish_KeepsDomainWhole()
	{
		string project = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Quartz.Presentation.csproj"));

		project.ShouldContain("<TrimmerRootAssembly Include=\"Quartz.Domain\" />");
	}
}
