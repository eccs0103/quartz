using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Prototype(string name, Lazy<Class?> @base, Module scope) : Container(name), IContainer<Tag, Operation>, IContainer<string, Variable>
{
	protected override Container? Layer => @base.Value?.Prototype;

	public bool TryRegister(string name, Operation operation)
	{
		return TryRegisterOverload(name, operation, scope);
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Operation? operation)
	{
		return TryReadOverload(tag, out operation);
	}

	public bool TryRegister(string name, Variable variable)
	{
		return TryRegisterVariable(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		return TryReadVariable(name, out variable);
	}
}
