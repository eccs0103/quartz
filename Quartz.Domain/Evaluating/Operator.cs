using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Operator(string name, Container? parent) : Container(name, parent)
{
	public bool TryRegisterOperation(Operation operation)
	{
		return Location.TryRegisterOperation(operation.Name, operation);
	}

	public bool TryReadOperation(Tag[] tags, Scope scope, [NotNullWhen(true)] out Operation? operation)
	{
		if (Location.TryReadOperation(Notation.Parameters(tags), out operation, false)) return true;
		foreach (Variable variable in Location.ScanVariables(false))
		{
			if (!(variable.Value.Content is Operation overload)) continue;
			if (tags.Length != overload.Parameters.Length) continue;
			if (tags.Zip(overload.Parameters).Any(pair => !pair.Second.Accepts(pair.First, scope))) continue;
			operation = overload;
			return true;
		}
		operation = null;
		return false;
	}
}
