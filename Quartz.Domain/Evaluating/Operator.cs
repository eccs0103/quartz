using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Operator(string name, Module scope) : Container<string, Variable>(name), IRegistry<Tag, Operation>
{
	public bool TryRegister(Tag tag, Operation operation)
	{
		return Items.TryRegister(tag.Name, new Variable(tag.Name, Value.Function(operation)));
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Operation? operation)
	{
		operation = null;
		if (Items.TryRead(Notation.Parameters(tag.Arguments), out Variable? exact) && exact.TryRead(out operation)) return true;
		foreach (Variable variable in this)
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
