using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Class(Tag tag, Lazy<Class?> @base, Type representation, Module scope) : Container<string, Variable>(tag.Name), IContainer<Tag, Operation>, IContainer<string, Variable>
{
	public Tag Tag => new(tag, this);
	public Class? Base => @base.Value;
	public Type Representation { get; } = representation;
	public string Source => scope.Source;
	public Operator Constructor { get; } = new(tag.Name, scope);
	public Prototype Prototype { get; } = new(tag.Name, @base, scope);

	public Class(Tag tag, Tag? @base, Type representation, Module scope) : this(tag, new Lazy<Class?>(() => @base != null && scope.TryRead(@base, out Class? type) ? type : null, LazyThreadSafetyMode.PublicationOnly), representation, scope)
	{
	}

	public bool TryRegister(string name, Operation operation)
	{
		TryRegisterItem(name, new Variable(name, Value.Function(new Operator(name, scope))));
		return TryReadItem(name, out Variable? variable) && variable.TryRead(out Operator? @operator) && @operator.TryRegister(operation.Name, operation);
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Operation? operation)
	{
		operation = null;
		return TryReadItem(tag.Symbol, out Variable? variable) && variable.TryRead(out Operator? @operator) && @operator.TryRead(tag, out operation);
	}

	public bool TryRegister(string name, Variable variable)
	{
		return TryRegisterItem(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		return TryReadItem(name, out variable) && !variable.TryRead(out Operator? _);
	}

	public bool Inherits(Class target)
	{
		return this == target || Base != null && Base.Inherits(target);
	}
}
