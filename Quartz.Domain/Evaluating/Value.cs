using System.Globalization;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public abstract class Value(Tag tag, object content)
{
	public static object Empty { get; } = new();
	public static Value Null { get; } = new Value<object>(Tag.Null, Empty);
	public static Value True { get; } = new Value<bool>(Tag.Boolean, true);
	public static Value False { get; } = new Value<bool>(Tag.Boolean, false);
	public Tag Tag { get; } = tag;
	public object Content { get; } = content;

	public static Value Boolean(bool condition)
	{
		if (condition) return True;
		return False;
	}

	public static Value Number(double number)
	{
		return new Value<double>(Tag.Number, number);
	}

	public static Value Character(char character)
	{
		return new Value<char>(Tag.Character, character);
	}

	public static Value Character(double code, Range<Position> range)
	{
		if (!double.IsInteger(code) || code < char.MinValue || code > char.MaxValue) throw new OutOfRangeIssue($"Code {Format(code, "R")}", char.MinValue, char.MaxValue + 1, range);
		return Character((char) code);
	}

	public static Value String(string text)
	{
		return new Value<string>(Tag.String, text);
	}

	public static Value Array(Tag content, Value[] elements)
	{
		return new Value<Value[]>(new Tag(Types.Array, [content]), elements);
	}

	public static Value MutableArray(Tag content, Value[] elements)
	{
		return new Value<Value[]>(new Tag(Types.MutableArray, [content]), elements);
	}

	public static Value Array(Value[] elements)
	{
		Tag tag = elements.Length > 0 ? elements[0].Tag : Tag.Any;
		if (elements.Any(element => element.Tag != tag)) tag = Tag.Any;
		return Array(tag, elements);
	}

	public static Value Sequence(Tag content, Sequence sequence)
	{
		return new Value<Sequence>(new Tag(Types.Sequence, [content]), sequence);
	}

	public static Value Type(Class type)
	{
		return new Value<Class>(Tag.Type, type);
	}

	public static Value Object(Tag tag, Instance instance)
	{
		return new Value<Instance>(tag, instance);
	}

	public static Value Module(Module module)
	{
		return new Value<Module>(Tag.Module, module);
	}

	public static Value Template(Template template)
	{
		return new Value<Template>(Tag.Template, template);
	}

	public static Value Function(Operator @operator)
	{
		return new Value<Operator>(Tag.Function, @operator);
	}

	public static Value Function(Operation operation)
	{
		return new Value<Operation>(Tag.Function, operation);
	}

	public static Value Error(string message)
	{
		return new Value<string>(Tag.Error, message);
	}

	public static Value From(Tag tag, object content)
	{
		switch (content)
		{
		case Value value: return value;
		case double number: return Number(number);
		case bool boolean: return Boolean(boolean);
		case char character: return Character(character);
		case string text: return String(text);
		default: return new Value<object>(tag, content);
		}
	}

	public static string Format(double number, string format)
	{
		if (double.IsNaN(number)) return Keywords.NotANumber;
		if (double.IsPositiveInfinity(number)) return Keywords.Infinity;
		if (double.IsNegativeInfinity(number)) return $"{Operators.Minus}{Keywords.Infinity}";
		return number.ToString(format, CultureInfo.InvariantCulture);
	}

	public Value<T> As<T>()
		where T : notnull
	{
		if (this is Value<T> value) return value;
		return new Value<T>(Tag, Unbox<T>());
	}

	public Value Expect(Tag tag, Module scope, Range<Position> range)
	{
		if (!tag.Accepts(Tag, scope)) throw new TypeMismatchIssue(tag.Describe(scope), Tag.Describe(scope), range);
		return this;
	}

	public Instance Extend(string name)
	{
		if (Content is Instance known) return known;
		Instance instance = new(name);
		instance.TryRegister(Keywords.From, new Variable(Keywords.From, Tag, this, false));
		return instance;
	}

	public Value Unwrap()
	{
		if (Content == Empty) return Null;
		if (!Tag.TryReadInner(out Tag? inner)) return this;
		return new Value<object>(inner, Content);
	}

	public Value ReadElement(double index, Range<Position> range)
	{
		Value[] elements = Unbox<Value[]>();
		if (!double.IsInteger(index) || index < 0 || index >= elements.Length) throw new OutOfRangeIssue(index, elements.Length, range);
		return elements[(int) index];
	}

	public Value WriteElement(double index, Value value, Range<Position> range)
	{
		Value[] elements = Unbox<Value[]>();
		if (!double.IsInteger(index) || index < 0 || index >= elements.Length) throw new OutOfRangeIssue(index, elements.Length, range);
		elements[(int) index] = value;
		return Null;
	}

	public Value Swap(double first, double second, Range<Position> range)
	{
		Value[] elements = Unbox<Value[]>();
		if (!double.IsInteger(first) || first < 0 || first >= elements.Length) throw new OutOfRangeIssue(first, elements.Length, range);
		if (!double.IsInteger(second) || second < 0 || second >= elements.Length) throw new OutOfRangeIssue(second, elements.Length, range);
		(elements[(int) first], elements[(int) second]) = (elements[(int) second], elements[(int) first]);
		return Null;
	}

	public T Unbox<T>()
		where T : notnull
	{
		if (this is Value<T> value) return value.Content;
		if (Content is Instance instance && instance.TryRead(Keywords.From, out Variable? origin)) return origin.Value.Unbox<T>();
		if (Content is T content) return content;
		throw new InvalidCastException($"Unable to convert '{Content}' from {Content.GetType().Name} to {typeof(T).Name}");
	}

	public Variable ReadData(IdentifierNode member, Class reader)
	{
		if (Content is Class owner)
		{
			if (!owner.TryRead(member.Name, out Variable? field)) throw new SymbolNotFoundIssue(member.Name, "Member variable", member.RangePosition);
			if (!reader.Inherits(owner)) throw new InaccessibleSymbolIssue(member.Name, member.RangePosition);
			return field;
		}
		if (!(Content is Instance instance) || Tag.Class == null || !Tag.Class.Prototype.TryRead(member.Name, out Variable? declared) || !instance.TryRead(member.Name, out Variable? variable)) throw new SymbolNotFoundIssue(member.Name, "Member variable", member.RangePosition);
		if (!reader.Prototype.TryRead(member.Name, out Variable? known) || known != declared) throw new InaccessibleSymbolIssue(member.Name, member.RangePosition);
		return variable;
	}

	public Value RunOperation(string name, Value[] arguments, Module location, Range<Position> range)
	{
		// Not uniform: indexed loop instead of a Select spread, −19% allocations and −13% evaluate time per operation call.
		Tag[] tags = new Tag[arguments.Length + 1];
		tags[0] = Tag;
		for (int index = 0; index < arguments.Length; index++) tags[index + 1] = arguments[index].Tag;
		if (!location.TryRead(Tag, out Class? type)) throw new SymbolNotFoundIssue(Tag.Name, "Type class", range);

		if (!type.Prototype.TryRead(new Tag(name, tags), out Operation? operation)) throw new NoMatchingOverloadIssue($"{Tag.Name}.{name}", [.. tags.Skip(1).Select(tag => tag.Describe(location))], range);
		return operation.Invoke([this, .. arguments], location, range);
	}
}

public class Value<T>(Tag tag, T content) : Value(tag, content)
	where T : notnull
{
	public new T Content { get; } = content;
}
