using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Class(Tag tag, Lazy<Class?> @base, Type representation, IScope scope) : Container(tag.Name, new Lazy<Container?>(() => null)), IContainer<Signature, Operation>, IContainer<string, Variable>
{
	private static int NextTypeId = 0;
	public int Id { get; } = Interlocked.Increment(ref NextTypeId);
	public Tag Tag => new(tag, this);
	public Class? Base => @base.Value;
	public Type Representation { get; } = representation;
	public string Source => scope.Source;
	public Operator Constructor { get; } = new(tag.Name);
	public Prototype Prototype { get; } = new(tag.Name, new Lazy<Container?>(() => @base.Value?.Prototype, LazyThreadSafetyMode.PublicationOnly));

	public Class(Tag tag, Tag? @base, Type representation, IScope scope) : this(tag, new Lazy<Class?>(() => @base != null && scope.TryRead(@base, out Class? type) ? type : null, LazyThreadSafetyMode.PublicationOnly), representation, scope)
	{
	}

	public bool TryRegister(string name, Operation operation)
	{
		return TryRegisterOverload(name, operation);
	}

	public bool TryRead(Signature signature, [NotNullWhen(true)] out Operation? operation)
	{
		return TryReadOverload(signature, out operation);
	}

	public bool TryRegister(string name, Variable variable)
	{
		return TryRegisterVariable(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		return TryReadVariable(name, out variable);
	}

	public bool Inherits(Class target)
	{
		return this == target || Base != null && Base.Inherits(target);
	}
}
