using Quartz.Application.Evaluating;
using Quartz.Application.Lexing;
using Quartz.Application.Parsing;
using Quartz.Domain.Exceptions;
using Quartz.Domain.Lexing;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;

namespace Quartz.Application;

public class Interpreter(Interpreter.Options options)
{
	public record Options(bool LogLexing = false, bool LogParsing = false);

	private static Lexer Lexer { get; } = new();
	private static Parser Parser { get; } = new();
	private static Runtime Runtime { get; } = new(Lexer, Parser);
	private const string Prompt = "prompt";
	private bool LogLexing { get; } = options.LogLexing;
	private bool LogParsing { get; } = options.LogParsing;

	public Interpreter() : this(new Options())
	{
	}

	public bool Run(string input, string name, string[] arguments)
	{
		ConsoleColor foreground = Console.ForegroundColor;
		try
		{
			Console.ForegroundColor = ConsoleColor.Cyan;
			Token[] tokens = Lexer.Tokenize(input);
#if DEBUG
			if (LogLexing && tokens.Length > 0) Console.WriteLine(string.Join<Token>(Environment.NewLine, tokens));
#endif
			Console.ForegroundColor = ConsoleColor.Magenta;
			ModuleNode tree = Parser.Parse(tokens);
#if DEBUG
			if (LogParsing && tokens.Length > 0) Console.WriteLine(tree);
#endif
			Console.ForegroundColor = ConsoleColor.Yellow;
			Runtime.Evaluate(tree, arguments);
			return true;
		}
		catch (Issue issue)
		{
			Console.WriteLine(issue.Describe(name));
			return false;
		}
		catch (Exception exception)
		{
			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine(exception.ToString());
			return false;
		}
		finally
		{
			Console.ForegroundColor = foreground;
		}
	}

	public bool WriteHeader()
	{
		try
		{
			foreach ((string name, string content) in Reflection.Generate(Runtime))
			{
				File.WriteAllText(name, content);
				Console.WriteLine(Path.GetFullPath(name));
			}
			return true;
		}
		catch (Exception exception)
		{
			Console.WriteLine($"Unable to write headers: {exception.Message}");
			return false;
		}
	}

	public void RunInteractiveMode()
	{
		foreach (string program in Source.ReadPrograms()) Run(program, Prompt, []);
	}

	public bool RunScriptMode(string path, string[] arguments)
	{
		try
		{
			return Run(Source.Fetch(path), path, arguments);
		}
		catch (Exception exception)
		{
			Console.WriteLine($"Unable to read code at '{path}': {exception.Message}");
			return false;
		}
	}
}
