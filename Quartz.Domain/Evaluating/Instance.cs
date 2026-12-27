using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Instance(string name, Value? parent) : Container<string, Variable>(name), IContainer<string, Variable>
{
	public Value? Parent { get; } = parent;

	public bool TryRegister(string name, Variable variable)
	{
		return TryRegisterItem(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		return TryReadItem(name, out variable);
	}
}
