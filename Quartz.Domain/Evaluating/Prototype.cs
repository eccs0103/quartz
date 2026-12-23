using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Prototype(string name, Lazy<Container?> parent) : Container(name, parent), IContainer<Signature, Operation>, IContainer<string, Variable>
{
	public bool TryRegister(string name, Operation operation)
	{
		return TryRegisterOverload(name, operation);
	}

	public bool TryRead(Signature signature, [NotNullWhen(true)] out Operation? operation)
	{
		return TryReadOverload(signature, out operation);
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
