using System.Diagnostics.CodeAnalysis;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public class Tag(string symbol, Tag[] arguments, string? name, Class? type) : IEquatable<Tag>
{
	public static Tag Any { get; } = new(Types.Any);
	public static Tag Null { get; } = new(Types.Null);
	public static Tag Boolean { get; } = new(Types.Boolean);
	public static Tag Number { get; } = new(Types.Number);
	public static Tag Character { get; } = new(Types.Character);
	public static Tag String { get; } = new(Types.String);
	public static Tag Function { get; } = new(Types.Function);
	public static Tag Type { get; } = new(Types.Type);
	public static Tag Module { get; } = new(Types.Module);
	public static Tag Template { get; } = new(Types.Template);
	public static Tag Error { get; } = new(Types.Error);
	public string Symbol { get; } = symbol;
	public Tag[] Arguments { get; } = arguments;
	// Not simplified: made on first read, because a call by name creates a Tag every time and never reads this.
	public string Name => name ??= $"{Symbol}{Brackets.OpenAngle}{Notation.List(Arguments)}{Brackets.CloseAngle}";
	public Class? Class { get; } = type;

	public Tag(string symbol) : this(symbol, [], symbol, null)
	{
	}

	public Tag(string symbol, Tag[] arguments) : this(symbol, arguments, null, null)
	{
	}

	public Tag(Tag tag, Class type) : this(tag.Symbol, tag.Arguments, tag.Name, type)
	{
	}

	public static bool operator ==(Tag? left, Tag? right)
	{
		if (ReferenceEquals(left, right)) return true;
		if (ReferenceEquals(left, null) || ReferenceEquals(right, null)) return false;
		if (left.Class != null && right.Class != null) return left.Class == right.Class;
		return left.Name == right.Name && left.Arguments.SequenceEqual(right.Arguments);
	}

	public static bool operator !=(Tag? left, Tag? right)
	{
		return !(left == right);
	}

	public static Tag Parse(string text)
	{
		if (text.EndsWith(Operators.Question, StringComparison.Ordinal)) return new Tag(Types.Nullable, [Parse(text.Substring(0, text.Length - 1))]);
		int open = text.IndexOf(Brackets.OpenAngle, StringComparison.Ordinal);
		if (!text.EndsWith(Brackets.CloseAngle, StringComparison.Ordinal) || open <= 0) return new Tag(text);

		string content = text.Substring(open + 1, text.Length - open - 2);
		List<Tag> arguments = [];
		int depth = 0;
		int start = 0;
		for (int cursor = 0; cursor < content.Length; cursor++)
		{
			if (content.AsSpan(cursor).StartsWith(Brackets.OpenAngle))
			{
				depth++;
				continue;
			}
			if (content.AsSpan(cursor).StartsWith(Brackets.CloseAngle))
			{
				depth--;
				continue;
			}
			if (depth == 0 && content.AsSpan(cursor).StartsWith(Separators.Comma))
			{
				arguments.Add(Parse(content.Substring(start, cursor - start).Trim()));
				start = cursor + 1;
			}
		}
		arguments.Add(Parse(content.Substring(start).Trim()));

		return new Tag(text.Substring(0, open), [.. arguments], text, null);
	}

	public bool TryReadInner([NotNullWhen(true)] out Tag? inner)
	{
		inner = null;
		if (Symbol != Types.Nullable || Arguments.Length != 1) return false;
		inner = Arguments[0];
		return true;
	}

	public bool IsOptional()
	{
		return Name == Types.Null || TryReadInner(out Tag? _);
	}

	public bool Accepts(Tag other, Module scope)
	{
		if (Name == Types.Any) return true;
		if (this == other) return true;
		if (TryReadInner(out Tag? inner))
		{
			if (other.Name == Types.Null) return true;
			return inner.Accepts(other, scope);
		}
		if (scope.TryRead(this, out Class? target) && scope.TryRead(other, out Class? type)) return type.Inherits(target);
		return false;
	}

	public string Describe(Module scope)
	{
		string name = Symbol;
		if (Arguments.Length > 0) name = $"{Symbol}{Brackets.OpenAngle}{Notation.List(Arguments.Select(argument => argument.Describe(scope)))}{Brackets.CloseAngle}";
		if (Class == null || !scope.TryRead(new Tag(Symbol, Arguments, Name, null), out Class? near) || near == Class) return name;
		return $"{name} from \"{Class.Source}\"";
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
