using Quartz.Application;

namespace Quartz.Presentation;

class Program
{
	private static void Main(string[] arguments)
	{
		Interpreter interpreter = new();

		if (arguments.Length != 1)
		{
			if (arguments.Length > 1) Console.WriteLine("Quartz runs one script; it opens the prompt for anything else.");
			interpreter.RunInteractiveMode();
			return;
		}

		if (arguments.FirstOrDefault() == "--header")
		{
			interpreter.WriteHeader();
			return;
		}

		interpreter.RunScriptMode(arguments[0]);
	}
}
