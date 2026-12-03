using Quartz.Application.Evaluating;
using Quartz.Application.Lexing;
using Quartz.Application.Metadata;
using Quartz.Application.Parsing;
using Quartz.Domain.Exceptions;
using Quartz.Domain.Lexing;
using Quartz.Domain.Parsing;
using Quartz.Shared;

namespace Quartz.Application;

public class Interpreter(Interpreter.Options options)
{
	public record Options(bool LogLexing = false, bool LogParsing = false);

	private static Lexer Lexer { get; } = new();
	private static Parser Parser { get; } = new();
	private static Runtime Runtime { get; } = new();
	private bool LogLexing { get; } = options.LogLexing;
	private bool LogParsing { get; } = options.LogParsing;

	public Interpreter() : this(new Options())
	{
	}

	public bool Run(string input)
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
			List<Node> trees = Parser.Parse(tokens);
#if DEBUG
			if (LogParsing && tokens.Length > 0) Console.WriteLine(string.Join(Environment.NewLine, trees));
#endif
			Console.ForegroundColor = ConsoleColor.Yellow;
			Runtime.Evaluate(trees);
			return true;
		}
		catch (Issue issue)
		{
			Console.WriteLine(issue.Message);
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
		foreach (string program in Source.ReadPrograms())
		{
			Run(program);
		}
	}

	public bool RunScriptMode(string path)
	{
		string code;
		try
		{
			code = Source.Fetch(path);
		}
		catch (Exception exception)
		{
			Console.WriteLine($"Unable to read code at '{path}': {exception.Message}");
			return false;
		}
		return Run(code);
	}
}
