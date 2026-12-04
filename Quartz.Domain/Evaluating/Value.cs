using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public abstract class Value(string tag, object content)
{
	public static object Empty { get; } = new();
	public static Value Null { get; } = new Value<object>(Types.Null, Empty);
	public static Value True { get; } = new Value<bool>(Types.Boolean, true);
	public static Value False { get; } = new Value<bool>(Types.Boolean, false);
	public string Tag { get; } = tag;
	public object Content { get; } = content;

	public static Value Boolean(bool condition)
	{
		if (condition) return True;
		return False;
	}

	public static Value Character(double code, Range<Position> range)
	{
		int value = (int) code;
		if (value < char.MinValue || value > char.MaxValue) throw new OutOfRangeIssue($"Code {value}", char.MinValue, char.MaxValue + 1, range);
		return new Value<char>(Types.Character, (char) value);
	}

	public Value[] Elements()
	{
		if (Content is string text) return [.. text.Select(character => new Value<char>(Types.Character, character))];
		return As<Value[]>().Content;
	}

	public Value<T> As<T>()
		where T : notnull
	{
		if (this is Value<T> value) return value;
		if (Content is T content) return new Value<T>(Tag, content);
		throw new InvalidCastException($"Unable to convert '{Content}' from {Content.GetType().Name} to {typeof(T).Name}");
	}

	public Value RunOperation(string name, Value[] arguments, Scope location, Range<Position> range)
	{
		string[] types = [Tag, .. arguments.Select(arg => arg.Tag)];
		if (!location.TryReadClass(Tag, out Class? type)) throw new SymbolNotFoundIssue(Tag, "Type class", range);

		if (!type.TryReadOperation(name, types, out Operation? operation2)) throw new NoMatchingOverloadIssue(name, types, range);
		return operation2.Invoke([this, .. arguments], location, range);
	}
}

public class Value<T>(string tag, T content) : Value(tag, content)
	where T : notnull
{
	public new T Content { get; } = content;
}
