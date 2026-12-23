using Quartz.Application;

namespace Quartz.UnitTests.Fixtures;

public static class Script
{
	private const string Imports = "from \"environment\" use { Console }; from \"generators\" use { Random };";

	private static Interpreter Interpreter { get; } = new();

	public static Outcome Run(string code)
	{
		return Run(code, string.Empty);
	}

	public static Outcome Run(string code, string input)
	{
		TextWriter output = Console.Out;
		TextReader reader = Console.In;
		using StringWriter writer = new();
		Console.SetOut(writer);
		Console.SetIn(new StringReader(input));
		try
		{
			bool success = Interpreter.Run(code, "script.qrz", []);
			return new Outcome(success, writer.ToString().ReplaceLineEndings("\n"));
		}
		finally
		{
			Console.SetOut(output);
			Console.SetIn(reader);
		}
	}

	public static Outcome RunMain(string body)
	{
		return RunMain(body, string.Empty);
	}

	public static Outcome RunMain(string body, string input)
	{
		return Run($"{Imports}\nDeveloper() {{ static main() Null {{\n{body}\n}} }}", input);
	}

	public static Outcome Write(string expression)
	{
		return RunMain($"Console.write({expression});");
	}
}
