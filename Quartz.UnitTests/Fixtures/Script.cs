using Quartz.Application;

namespace Quartz.UnitTests.Fixtures;

public static class Script
{
	private const string Imports = "from \"system\" use { Console, Math, Random };";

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
			bool success = Interpreter.Run(code);
			return new Outcome(success, writer.ToString().ReplaceLineEndings("\n"));
		}
		finally
		{
			Console.SetOut(output);
			Console.SetIn(reader);
		}
	}

	public static Outcome Main(string body)
	{
		return Run($"{Imports}\nmain() Null {{\n{body}\n}}");
	}

	public static Outcome Main(string body, string input)
	{
		return Run($"{Imports}\nmain() Null {{\n{body}\n}}", input);
	}

	public static Outcome Write(string expression)
	{
		return Main($"Console.write({expression});");
	}
}
