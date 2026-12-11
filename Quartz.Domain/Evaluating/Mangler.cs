using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public static class Mangler
{
	public static string List<T>(T[] items)
	{
		return string.Join(", ", items);
	}

	public static string Parameters<T>(T[] parameters)
	{
		return $"({List(parameters)})";
	}

	public static string Collection<T>(T[] items)
	{
		return $"[{List(items)}]";
	}

	public static string Generics<T>(string target, T[] generics)
	{
		return $"{target}<{List(generics)}>";
	}

	public static bool IsGeneric(string tag, [NotNullWhen(true)] out string? template, [NotNullWhen(true)] out string[]? arguments)
	{
		if (!tag.EndsWith('>'))
		{
			template = null;
			arguments = null;
			return false;
		}

		int separator = tag.IndexOf('<');
		if (separator <= 0)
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
		if (tag.EndsWith('?'))
		{
			inner = tag.Substring(0, tag.Length - 1);
			return true;
		}
		if (tag.StartsWith("Nullable<", StringComparison.Ordinal) && tag.EndsWith('>'))
		{
			inner = tag.Substring(9, tag.Length - 10);
			return true;
		}
		inner = null;
		return false;
	}
}
