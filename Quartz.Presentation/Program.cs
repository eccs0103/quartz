using System.Text;
using Quartz.Application;
using Quartz.Domain;

namespace Quartz.Presentation;

internal class Program
{
	private const string Name = "quartz";
	private const string PathOption = "--path";
	private const string HeaderOption = "--header";

	private static void Main(string[] arguments)
	{
		Encoding output = Console.OutputEncoding;
		Encoding input = Console.InputEncoding;
		Console.OutputEncoding = Encoding.UTF8;
		Console.InputEncoding = Encoding.UTF8;
		try
		{
			Dispatch(arguments);
		}
		finally
		{
			Console.OutputEncoding = output;
			Console.InputEncoding = input;
		}
	}

	private static void Dispatch(string[] arguments)
	{
		if (arguments.Length == 0)
		{
			new Interpreter([]).RunInteractiveMode();
			return;
		}

		if (arguments.Length >= 2 && arguments[0] == PathOption)
		{
			if (!new Interpreter([.. arguments.Skip(2)]).RunScriptMode(arguments[1])) Environment.ExitCode = 1;
			return;
		}

		if (arguments.Length == 1 && arguments[0] == HeaderOption)
		{
			if (!new Interpreter([]).WriteHeader()) Environment.ExitCode = 1;
			return;
		}

		Console.Error.WriteLine($"No overload of {Name} takes ({Notation.List(arguments)}). Use one of:");
		Console.Error.WriteLine($"\t{Name}");
		Console.Error.WriteLine($"\t{Name} {PathOption} <path> [arguments…]");
		Console.Error.WriteLine($"\t{Name} {HeaderOption}");
		Environment.ExitCode = 1;
	}
}
