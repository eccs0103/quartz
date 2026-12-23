using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Instance(string name) : Container(name, new Lazy<Container?>(() => null)), IContainer<string, Variable>
{
	public bool TryRegister(string name, Variable variable)
	{
		return TryRegisterVariable(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		return TryReadVariable(name, out variable);
	}
}
