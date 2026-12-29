using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Class(Tag tag, Lazy<Class?> @base, Type representation, Module scope) : Container<string, Variable>(tag.Name), IRegistry<Tag, Operation>, IRegistry<string, Variable>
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

	public bool TryRegister(Tag tag, Operation operation)
	{
		Items.TryRegister(tag.Symbol, new Variable(tag.Symbol, Value.Function(new Operator(tag.Symbol, scope))));
		return Items.TryRead(tag.Symbol, out Variable? variable) && variable.TryRead(out Operator? @operator) && @operator.TryRegister(new Tag(operation.Name), operation);
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Operation? operation)
	{
		if (Items.TryRead(tag.Symbol, out Variable? variable) && variable.TryRead(out Operator? @operator) && @operator.TryRead(tag, out operation)) return true;
		operation = null;
		return scope.TryRead(Tag.Type, out Class? type) && type.Prototype.TryRead(tag, out operation);
	}

	public bool TryRegister(string name, Variable variable)
	{
		return Items.TryRegister(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		return Items.TryRead(name, out variable) && !variable.TryRead(out Operator? _);
	}

	public bool Inherits(Class target)
	{
		return this == target || Base != null && Base.Inherits(target);
	}
}
