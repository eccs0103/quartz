using System.Text;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain;

public static class Notation
{
	private static Dictionary<char, char> Escapes { get; } = new()
	{
		{ '\n', 'n' },
		{ '\t', 't' },
		{ '\r', 'r' },
		{ '\0', '0' },
		{ Brackets.Backslash[0], Brackets.Backslash[0] },
		{ Brackets.Quote[0], Brackets.Quote[0] },
		{ Brackets.Apostrophe[0], Brackets.Apostrophe[0] },
		{ Brackets.OpenBrace[0], Brackets.OpenBrace[0] },
		{ Brackets.CloseBrace[0], Brackets.CloseBrace[0] },
	};

	public static string List<T>(IEnumerable<T> items)
	{
		return string.Join($"{Separators.Comma} ", items);
	}

	public static string Parameters<T>(IEnumerable<T> parameters)
	{
		return $"{Brackets.OpenParenthesis}{List(parameters)}{Brackets.CloseParenthesis}";
	}

	public static string Operator(string name)
	{
		return $"{Brackets.OpenBracket}{name}{Brackets.CloseBracket}";
	}

	public static string Collection<T>(IEnumerable<T> items)
	{
		return $"{Brackets.OpenBracket}{List(items)}{Brackets.CloseBracket}";
	}

	public static string Block<T>(IEnumerable<T> items, string indent)
	{
		string lines = string.Concat(items.Select(item => $"{Environment.NewLine}{item}"));
		return $"{Brackets.OpenBrace}{lines.Replace(Environment.NewLine, $"{Environment.NewLine}{indent}")}{Environment.NewLine}{Brackets.CloseBrace}";
	}

	public static string Escape(string text)
	{
		return string.Concat(text.Select((character) => Escapes.TryGetValue(character, out char letter) ? $"{Brackets.Backslash}{letter}" : character.ToString()));
	}

	public static string Unescape(string text)
	{
		StringBuilder builder = new();
		for (int cursor = 0; cursor < text.Length; cursor++)
		{
			if (text[cursor] != Brackets.Backslash[0])
			{
				builder.Append(text[cursor]);
				continue;
			}
			cursor++;
			builder.Append(Escapes.Single(pair => pair.Value == text[cursor]).Key);
		}
		return builder.ToString();
	}
}
