using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public abstract class Container(string name) : IEnumerable<Variable>
{
	private Dictionary<string, Variable> Variables { get; } = [];
	public string Name { get; } = name;
	protected virtual Container? Layer => null;

	public IEnumerator<Variable> GetEnumerator()
	{
		return Variables.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	protected bool TryRegisterVariable(string name, Variable variable)
	{
		return Variables.TryAdd(name, variable);
	}

	protected bool TryRegisterValue(string name, Value value)
	{
		return TryRegisterVariable(name, new Variable(name, value.Tag, value, false));
	}

	protected bool TryRegisterOverload(string name, Operation operation, Module scope)
	{
		if (!Variables.TryGetValue(name, out Variable? variable))
		{
			variable = new Variable(name, Tag.Function, Value.Function(new Operator(name, scope)), false);
			Variables.Add(name, variable);
		}
		return variable.Value is Value<Operator> typed && typed.Content.TryRegister(operation.Name, operation);
	}

	protected bool TryReadVariable(string name, [NotNullWhen(true)] out Variable? variable)
	{
		// Not uniform: data asks the next layer first, so a child that repeats its parent's data name still reads the parent's.
		if (Layer != null && Layer.TryReadVariable(name, out variable)) return true;
		if (Variables.TryGetValue(name, out variable) && !(variable.Value is Value<Operator>)) return true;
		variable = null;
		return false;
	}

	protected bool TryReadValue<T>(string name, [NotNullWhen(true)] out T? content)
		where T : class
	{
		content = null;
		if (Variables.TryGetValue(name, out Variable? variable))
		{
			if (variable.Value is Value<T> typed) content = typed.Content;
			return content != null;
		}
		return Layer != null && Layer.TryReadValue(name, out content);
	}

	protected bool TryReadOverload(Tag tag, [NotNullWhen(true)] out Operation? operation)
	{
		if (Variables.TryGetValue(tag.Symbol, out Variable? variable) && variable.Value is Value<Operator> typed && typed.Content.TryRead(tag, out operation)) return true;
		operation = null;
		return Layer != null && Layer.TryReadOverload(tag, out operation);
	}
}
