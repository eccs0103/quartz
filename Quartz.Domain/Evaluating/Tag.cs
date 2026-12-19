using System.Diagnostics.CodeAnalysis;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public class Tag : IEquatable<Tag>
{
	public string Template { get; }
	public Tag[] Arguments { get; }
	public string Name { get; }

	private Tag(string template, Tag[] arguments, string name)
	{
		Template = template;
		Arguments = arguments;
		Name = name;
	}

	public Tag(string template) : this(template, [], template)
	{
	}

	public Tag(string template, Tag[] arguments) : this(template, arguments, $"{template}{Brackets.OpenAngle}{Notation.List(arguments)}{Brackets.CloseAngle}")
	{
	}

	// A string converts by parsing it: hot paths compare and pass Tag values, never strings.
	public static implicit operator Tag(string text)
	{
		return Parse(text);
	}

	public static bool operator ==(Tag? left, Tag? right)
	{
		if (ReferenceEquals(left, right)) return true;
		if (ReferenceEquals(left, null) || ReferenceEquals(right, null)) return false;
		return left.Name == right.Name;
	}

	public static bool operator !=(Tag? left, Tag? right)
	{
		return !(left == right);
	}

	public static Tag Parse(string text)
	{
		if (text.EndsWith(Operators.Question, StringComparison.Ordinal)) return new Tag(Types.Nullable, [Parse(text.Substring(0, text.Length - 1))], text);
		int separator = text.IndexOf(Brackets.OpenAngle, StringComparison.Ordinal);
		if (!text.EndsWith(Brackets.CloseAngle, StringComparison.Ordinal) || separator <= 0) return new Tag(text);

		string content = text.Substring(separator + 1, text.Length - separator - 2);
		List<Tag> arguments = [];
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
				arguments.Add(Parse(content.Substring(start, cursor - start).Trim()));
				start = cursor + 1;
			}
		}
		arguments.Add(Parse(content.Substring(start).Trim()));

		return new Tag(text.Substring(0, separator), [.. arguments], text);
	}

	public bool TryReadInner([NotNullWhen(true)] out Tag? inner)
	{
		inner = null;
		if (Template != Types.Nullable || Arguments.Length != 1) return false;
		inner = Arguments[0];
		return true;
	}

	public bool IsOptional()
	{
		return Name == Types.Null || TryReadInner(out Tag? _);
	}

	public bool Accepts(Tag value, Scope scope)
	{
		if (Name == Types.Any) return true;
		if (this == value) return true;
		if (TryReadInner(out Tag? inner))
		{
			if (value.Name == Types.Null) return true;
			return inner.Accepts(value, scope);
		}
		if (scope.TryReadClass(this, out Class? target) && scope.TryReadClass(value, out Class? type)) return type.Inherits(target);
		return false;
	}

	public Tag Substitute(string[] generics, Class[] arguments)
	{
		if (Arguments.Length == 0) return this;
		IEnumerable<Tag> substituted = Arguments.Select((argument) =>
		{
			int index = Array.IndexOf(generics, argument.Name);
			if (index < 0) return argument;
			return arguments[index].Tag;
		});
		return new Tag(Template, [.. substituted]);
	}

	public bool Equals(Tag? other)
	{
		return this == other;
	}

	public override bool Equals(object? other)
	{
		return other is Tag tag && this == tag;
	}

	public override int GetHashCode()
	{
		return Name.GetHashCode(StringComparison.Ordinal);
	}

	public override string ToString()
	{
		return Name;
	}
}
