using System.Diagnostics.CodeAnalysis;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public abstract class Container(string name, Lazy<Container?> parent)
{
	private Dictionary<string, Variable> Variables { get; } = [];
	public string Name { get; } = name;

	public Container(string name, Container? parent) : this(name, new Lazy<Container?>(parent))
	{
	}

	public IEnumerable<Variable> ScanVariables()
	{
		return Variables.Values;
	}

	protected bool TryRegisterVariable(string name, Variable variable)
	{
		return Variables.TryAdd(name, variable);
	}

	protected bool TryRegisterValue(string name, Value value)
	{
		return TryRegisterVariable(name, new Variable(name, value.Tag, value, false));
	}

	protected bool TryRegisterOverload(string name, Operation operation)
	{
		if (!Variables.TryGetValue(name, out Variable? variable))
		{
			variable = new Variable(name, Tag.Function, Value.Function(new Operator(name)), false);
			Variables.Add(name, variable);
		}
		return variable.Value is Value<Operator> typed && typed.Content.TryRegister(operation.Name, operation);
	}

	protected bool TryReadVariable(string name, [NotNullWhen(true)] out Variable? variable)
	{
		// Not uniform: data asks the next layer first, so a child that repeats its parent's data name still reads the parent's.
		if (parent.Value != null && parent.Value.TryReadVariable(name, out variable)) return true;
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
		return parent.Value != null && parent.Value.TryReadValue(name, out content);
	}

	protected bool TryReadOverload(Signature signature, [NotNullWhen(true)] out Operation? operation)
	{
		if (Variables.TryGetValue(signature.Name, out Variable? variable) && variable.Value is Value<Operator> typed && typed.Content.TryRead(signature, out operation)) return true;
		operation = null;
		return parent.Value != null && parent.Value.TryReadOverload(signature, out operation);
	}

	protected bool TryReadClass(Tag tag, [NotNullWhen(true)] out Class? type)
	{
		type = tag.Class;
		if (type != null || TryReadValue(tag.Name, out type)) return true;
		if (!TryReadValue(tag.Symbol, out Template? template)) return false;
		Class[] arguments = new Class[tag.Arguments.Length];
		for (int index = 0; index < arguments.Length; index++)
		{
			if (!TryReadClass(tag.Arguments[index], out Class? argument)) return false;
			arguments[index] = argument;
		}
		if (template.ScanVariables().Count() != arguments.Length) return false;
		// Named after the argument classes, never re-read by name: inside MutableArray<Nullable<C>> the name C means Nullable<C>, so reading Nullable<C> again there never ends.
		type = template.Assemble(new Tag(tag.Symbol, [.. arguments.Select(argument => argument.Tag)]), arguments, ~Position.Zero);
		return true;
	}
}
