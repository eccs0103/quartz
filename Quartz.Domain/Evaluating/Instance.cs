using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Instance(Tag tag, object content, Instance? parent) : Value<object>(tag, content)
{
	private Scope Data { get; } = parent?.Data ?? new(tag.Name, null);

	public Instance(Tag tag) : this(tag, new object(), null)
	{
	}

	public bool TryRegisterData(string name, Tag tag, Value value)
	{
		return Data.TryRegisterVariable(name, tag, value, true);
	}

	public bool TryReadData(string name, [NotNullWhen(true)] out Variable? variable)
	{
		return Data.TryReadVariable(name, out variable, false);
	}

	public override Instance Extend(Tag tag)
	{
		return new Instance(tag, Content, this);
	}
}
