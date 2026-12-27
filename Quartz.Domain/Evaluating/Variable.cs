using System.Diagnostics.CodeAnalysis;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class Variable(string name, Tag tag, Value value, bool mutable)
{
	public string Name { get; } = name;
	public Tag Tag { get; } = tag;
	public Value Value { get; private set; } = value;
	public bool Mutable { get; } = mutable;

	public Variable(string name, Value value) : this(name, value.Tag, value, false)
	{
	}

	public bool TryRead<T>([NotNullWhen(true)] out T? content)
		where T : class
	{
		content = null;
		if (Value is Value<T> typed) content = typed.Content;
		return content != null;
	}

	public void Assign(Value newValue, Module scope, Range<Position> range)
	{
		if (!Mutable) throw new ImmutableAssignmentIssue(Name, range);
		if (!Tag.Accepts(newValue.Tag, scope)) throw new TypeMismatchIssue(Tag.Describe(scope), newValue.Tag.Describe(scope), range);
		Value = newValue;
	}
}
