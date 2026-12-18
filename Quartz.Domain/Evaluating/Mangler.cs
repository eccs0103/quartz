using System.Diagnostics.CodeAnalysis;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public static class Mangler
{
	public static string List<T>(IEnumerable<T> items)
	{
		return string.Join($"{Separators.Comma} ", items);
	}

	public static string Parameters<T>(IEnumerable<T> parameters)
	{
		return $"{Brackets.OpenParen}{List(parameters)}{Brackets.CloseParen}";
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

	public static string Generics<T>(string target, IEnumerable<T> generics)
	{
		return $"{target}{Brackets.OpenAngle}{List(generics)}{Brackets.CloseAngle}";
	}

	public static bool IsGeneric(string tag, [NotNullWhen(true)] out string? template, [NotNullWhen(true)] out string[]? arguments)
	{
		if (tag.EndsWith(Operators.Question, StringComparison.Ordinal))
		{
			template = Types.Nullable;
			arguments = [tag.Substring(0, tag.Length - 1)];
			return true;
		}
		int separator = tag.IndexOf(Brackets.OpenAngle, StringComparison.Ordinal);
		if (!tag.EndsWith(Brackets.CloseAngle, StringComparison.Ordinal) || separator <= 0)
		{
			template = null;
			arguments = null;
			return false;
		}

		template = tag.Substring(0, separator);
		string content = tag.Substring(separator + 1, tag.Length - separator - 2);

		List<string> found = [];
		int brackets = 0;
		int start = 0;
		for (int cursor = 0; cursor < content.Length; cursor++)
		{
			if (content[cursor] == Brackets.OpenAngle[0])
			{
				brackets++;
				continue;
			}
			if (content[cursor] == Brackets.CloseAngle[0])
			{
				brackets--;
				continue;
			}
			if (content[cursor] == Separators.Comma[0] && brackets == 0)
			{
				found.Add(content.Substring(start, cursor - start).Trim());
				start = cursor + 1;
			}
		}
		found.Add(content.Substring(start).Trim());
		arguments = [.. found];

		return true;
	}

	public static bool IsNullable(string tag, [NotNullWhen(true)] out string? inner)
	{
		inner = null;
		if (!IsGeneric(tag, out string? template, out string[]? arguments) || template != Types.Nullable || arguments.Length != 1) return false;
		inner = arguments[0];
		return true;
	}
}
