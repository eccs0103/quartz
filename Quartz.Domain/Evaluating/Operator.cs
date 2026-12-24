using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Operator(string name, Module scope) : Container(name, new Lazy<Container?>(() => null)), IContainer<Tag, Operation>
{
	public bool TryRegister(string name, Operation operation)
	{
		return TryRegisterValue(name, Value.Function(operation));
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Operation? operation)
	{
		if (TryReadValue(Notation.Parameters(tag.Arguments), out operation)) return true;
		foreach (Variable variable in ScanVariables())
		{
			if (!(variable.Value.Content is Operation overload)) continue;
			if (tag.Arguments.Length != overload.Parameters.Length) continue;
			if (tag.Arguments.Zip(overload.Parameters).Any(pair => !pair.Second.Accepts(pair.First, scope))) continue;
			operation = overload;
			return true;
		}
		operation = null;
		return false;
	}
}
