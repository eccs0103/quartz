using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Prototype(string name, Lazy<Class?> @base, Module scope) : Container<string, Variable>(name), IContainer<Tag, Operation>, IContainer<string, Variable>
{
	protected override Prototype? Layer => @base.Value?.Prototype;

	public bool TryRegister(string name, Operation operation)
	{
		TryRegisterItem(name, new Variable(name, Value.Function(new Operator(name, scope))));
		return TryReadItem(name, out Variable? variable) && variable.TryRead(out Operator? @operator) && @operator.TryRegister(operation.Name, operation);
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Operation? operation)
	{
		if (TryReadItem(tag.Symbol, out Variable? variable) && variable.TryRead(out Operator? @operator) && @operator.TryRead(tag, out operation)) return true;
		operation = null;
		return Layer != null && Layer.TryRead(tag, out operation);
	}

	public bool TryRegister(string name, Variable variable)
	{
		return TryRegisterItem(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		// Not uniform: data asks the next layer first, so a child that repeats its parent's data name still reads the parent's.
		if (Layer != null && Layer.TryRead(name, out variable)) return true;
		return TryReadItem(name, out variable) && !variable.TryRead(out Operator? _);
	}
}
