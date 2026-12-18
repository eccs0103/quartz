using System.Diagnostics.CodeAnalysis;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public static class Mangler
{
	public static string List<T>(IEnumerable<T> items)
	{
		return string.Join(", ", items);
	}

	public static string Parameters<T>(IEnumerable<T> parameters)
	{
		return $"({List(parameters)})";
	}

	public static string Collection<T>(IEnumerable<T> items)
	{
		return $"[{List(items)}]";
	}

	public static string Block<T>(IEnumerable<T> items, string indent)
	{
		string lines = string.Concat(items.Select(item => $"{Environment.NewLine}{item}"));
		return $"{Brackets.OpenBrace}{lines.Replace(Environment.NewLine, $"{Environment.NewLine}{indent}")}{Environment.NewLine}{Brackets.CloseBrace}";
	}

	public static string Generics<T>(string target, IEnumerable<T> generics)
	{
		return $"{target}<{List(generics)}>";
	}

	public static bool IsGeneric(string tag, [NotNullWhen(true)] out string? template, [NotNullWhen(true)] out string[]? arguments)
	{
		if (tag.EndsWith('?'))
		{
			template = Types.Nullable;
			arguments = [tag.Substring(0, tag.Length - 1)];
			return true;
		}
		int separator = tag.IndexOf('<');
		if (!tag.EndsWith('>') || separator <= 0)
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
			if (content[cursor] == '<')
			{
				brackets++;
				continue;
			}
			if (content[cursor] == '>')
			{
				brackets--;
				continue;
			}
			if (content[cursor] == ',' && brackets == 0)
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
