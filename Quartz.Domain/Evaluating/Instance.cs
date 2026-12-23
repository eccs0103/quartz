using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Instance(Tag tag, object content, Instance? parent) : Value<object>(tag, content), IContainer<string, Variable>
{
	private Scope Data { get; } = parent?.Data ?? new(tag.Name, null);

	public Instance(Tag tag) : this(tag, new object(), null)
	{
	}

	public bool TryRegister(string name, Variable variable)
	{
		return Data.TryRegisterVariable(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		return Data.TryReadVariable(name, out variable, false);
	}

	public override Instance Extend(Tag tag)
	{
		return new Instance(tag, Content, this);
	}
}
