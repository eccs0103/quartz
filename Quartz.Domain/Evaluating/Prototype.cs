using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Prototype(string name, Tag? @base, Container? parent) : Container(name, parent), IContainer<Signature, Operation>, IContainer<string, Variable>
{
	private Container? Owner { get; } = parent;
	private Dictionary<string, Variable> Data { get; } = [];
	private Class? Parent { get; set; } = null;

	public bool TryReadBase([NotNullWhen(true)] out Class? type)
	{
		type = Parent;
		if (type != null) return true;
		if (@base == null || !Location.TryReadClass(@base, out type)) return false;
		for (Class? ancestor = type; ancestor != null; ancestor = ancestor.Prototype.Parent)
		{
			if (ancestor.Prototype == this) return false;
		}
		Parent = type;
		return true;
	}

	internal bool HasData(string name)
	{
		return Data.ContainsKey(name);
	}

	public bool TryRegister(string name, Operation operation)
	{
		if (HasData(name) || Owner is Substitution && Owner.IsDeclared(name)) return false;
		return Location.TryRegisterOverload(name, operation, this);
	}

	public bool TryRead(Signature signature, [NotNullWhen(true)] out Operation? operation)
	{
		if (Location.TryReadOperator(signature.Name, out Operator? @operator, false) && @operator.TryRead(signature, out operation)) return true;
		if (TryReadBase(out Class? baseClass)) return baseClass.Prototype.TryRead(signature, out operation);
		operation = null;
		return false;
	}

	public bool TryRegister(string name, Variable variable)
	{
		if (IsDeclared(name)) return false;
		return Data.TryAdd(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		if (TryReadBase(out Class? baseClass) && baseClass.Prototype.TryRead(name, out variable)) return true;
		return Data.TryGetValue(name, out variable);
	}
}
