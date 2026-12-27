using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Prototype(string name, Lazy<Class?> @base, Module scope) : Container<string, Variable>(name, new Lazy<Layer<string, Variable>?>(() => @base.Value?.Prototype.Items, LazyThreadSafetyMode.PublicationOnly)), IRegistry<Tag, Operation>, IRegistry<string, Variable>
{
	private Prototype? Parent => @base.Value?.Prototype;

	public bool TryRegister(Tag tag, Operation operation)
	{
		Items.TryRegister(tag.Symbol, new Variable(tag.Symbol, Value.Function(new Operator(tag.Symbol, scope))));
		return Items.TryRead(tag.Symbol, out Variable? variable) && variable.TryRead(out Operator? @operator) && @operator.TryRegister(new Tag(operation.Name), operation);
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Operation? operation)
	{
		if (Items.TryRead(tag.Symbol, out Variable? variable) && variable.TryRead(out Operator? @operator) && @operator.TryRead(tag, out operation)) return true;
		operation = null;
		return Parent != null && Parent.TryRead(tag, out operation);
	}

	public bool TryRegister(string name, Variable variable)
	{
		return Items.TryRegister(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		// Not uniform: data asks the next layer first, so a child that repeats its parent's data name still reads the parent's.
		if (Parent != null && Parent.TryRead(name, out variable)) return true;
		return Items.TryRead(name, out variable) && !variable.TryRead(out Operator? _);
	}
}
