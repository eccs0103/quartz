using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Operator(string name, Scope location) : Container(name, location)
{
	public bool TryRegisterOperation(Operation operation)
	{
		return Location.TryRegisterOperation(operation.Name, operation);
	}

	public bool TryReadOperation(IEnumerable<string> parameters, [NotNullWhen(true)] out Operation? operation)
	{
		string[] tags = [.. parameters];
		if (Location.TryReadOperation(Mangler.Parameters(tags), out operation, false)) return true;
		foreach (Variable variable in Location.ScanVariables(false))
		{
			if (!(variable.Value.Content is Operation overload)) continue;
			if (tags.Length != overload.Parameters.Length) continue;
			if (tags.Zip(overload.Parameters).Any(pair => !pair.Second.Accepts(pair.First, Location))) continue;
			operation = overload;
			return true;
		}
		operation = null;
		return false;
	}
}
