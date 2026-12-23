using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Operator(string name, Container? parent) : Container(name, parent), IContainer<Signature, Operation>
{
	public bool TryRegister(string name, Operation operation)
	{
		return Location.TryRegisterOperation(name, operation);
	}

	public bool TryRead(Signature signature, [NotNullWhen(true)] out Operation? operation)
	{
		if (Location.TryReadOperation(Notation.Parameters(signature.Parameters), out operation, false)) return true;
		foreach (Variable variable in ScanVariables())
		{
			if (!(variable.Value.Content is Operation overload)) continue;
			if (signature.Parameters.Length != overload.Parameters.Length) continue;
			if (signature.Parameters.Zip(overload.Parameters).Any(pair => !pair.Second.Accepts(pair.First, signature.Scope))) continue;
			operation = overload;
			return true;
		}
		operation = null;
		return false;
	}
}
