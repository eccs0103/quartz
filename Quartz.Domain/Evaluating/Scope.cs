using System.Diagnostics.CodeAnalysis;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public class Scope(string name, Scope? parent)
{
	private Dictionary<string, Variable> Variables { get; } = [];
	public string Name { get; } = name;
	private Scope? Parent { get; } = parent;
	private string Path
	{
		get
		{
			if (Parent == null) return Name;
			return $"{Parent.Path}.{Name}";
		}
	}

	public Scope GetSubscope(string name)
	{
		return new Scope(name, this);
	}

	public override string ToString()
	{
		return $"<{Path}>";
	}

	public bool TryRegisterVariable(string name, Tag tag, Value value, bool mutable = false)
	{
		return TryRegisterVariable(name, new Variable(name, tag, value, mutable));
	}

	public bool TryRegisterVariable(string name, Variable variable)
	{
		return Variables.TryAdd(name, variable);
	}

	// Not simplified: one register method per kind, like Class and Module; a merged TryRegisterVariable(name, value) breaks that family (owner, 2026-12-19).
	public bool TryRegisterClass(string name, Class type)
	{
		Value value = Value.Type(type);
		return TryRegisterVariable(name, value.Tag, value);
	}

	public bool TryRegisterModule(string name, Module module)
	{
		Value value = Value.Module(module);
		return TryRegisterVariable(name, value.Tag, value);
	}

	public bool TryRegisterTemplate(string name, Template template)
	{
		Value value = Value.Template(template);
		return TryRegisterVariable(name, value.Tag, value);
	}

	public bool TryRegisterOperator(string name, Operator @operator)
	{
		Value value = Value.Function(@operator);
		return TryRegisterVariable(name, value.Tag, value);
	}

	public bool TryRegisterOperation(string name, Operation operation)
	{
		Value value = Value.Function(operation);
		return TryRegisterVariable(name, value.Tag, value);
	}

	public bool TryRegisterOverload(string name, Operation operation, Container owner)
	{
		if (!TryReadOperator(name, out Operator? @operator, false))
		{
			@operator = new Operator(name, owner);
			if (!TryRegisterOperator(name, @operator)) return false;
		}
		return @operator.TryRegister(operation.Name, operation);
	}

	public bool TryReadVariable(string name, [NotNullWhen(true)] out Variable? variable, bool deep = true)
	{
		if (Variables.TryGetValue(name, out variable)) return true;
		if (deep && Parent != null && Parent.TryReadVariable(name, out variable)) return true;
		variable = null;
		return false;
	}

	public bool TryReadClass(Tag tag, [NotNullWhen(true)] out Class? type, bool deep = true)
	{
		type = tag.Class;
		if (type != null) return true;
		if (Variables.TryGetValue(tag.Name, out Variable? variable))
		{
			if (!(variable.Value is Value<Class> typed)) return false;
			type = typed.Content;
			return true;
		}
		if (deep && Parent != null && Parent.TryReadClass(tag, out type)) return true;
		if (!TryReadTemplate(tag.Symbol, out Template? definition, deep)) return false;
		Class[] arguments = new Class[tag.Arguments.Length];
		for (int index = 0; index < arguments.Length; index++)
		{
			if (!TryReadClass(tag.Arguments[index], out Class? generic, deep)) return false;
			arguments[index] = generic;
		}
		if (!definition.Accepts(arguments.Length)) return false;
		// Named after the argument classes, never re-read by name: inside MutableArray<Nullable<C>> the name C means Nullable<C>, so reading Nullable<C> again there never ends.
		type = definition.Assemble(new Tag(tag.Symbol, [.. arguments.Select(argument => argument.Tag)]), arguments, ~Position.Zero);
		return true;
	}

	public bool TryReadModule(string name, [NotNullWhen(true)] out Module? module, bool deep = true)
	{
		if (TryReadVariable(name, out Variable? variable, deep) && variable.Value is Value<Module> typed)
		{
			module = typed.Content;
			return true;
		}
		module = null;
		return false;
	}

	// Not simplified: one reader per kind, like Class and Module; a generic TryRead<T> breaks that family and TryReadClass stays special (owner, 2026-12-19).
	public bool TryReadTemplate(string name, [NotNullWhen(true)] out Template? template, bool deep = true)
	{
		if (TryReadVariable(name, out Variable? variable, deep) && variable.Value is Value<Template> typed)
		{
			template = typed.Content;
			return true;
		}
		template = null;
		return false;
	}

	public bool TryReadOperator(string name, [NotNullWhen(true)] out Operator? @operator, bool deep = true)
	{
		if (TryReadVariable(name, out Variable? variable, deep) && variable.Value is Value<Operator> typed)
		{
			@operator = typed.Content;
			return true;
		}
		@operator = null;
		return false;
	}

	public bool TryReadOperation(string name, [NotNullWhen(true)] out Operation? operation, bool deep = true)
	{
		if (TryReadVariable(name, out Variable? variable, deep) && variable.Value is Value<Operation> typed)
		{
			operation = typed.Content;
			return true;
		}
		operation = null;
		return false;
	}

	public IEnumerable<Variable> ScanVariables(bool deep = true)
	{
		foreach (Variable variable in Variables.Values)
		{
			yield return variable;
			if (!deep || !(variable.Value.Content is Module module)) continue;
			foreach (Variable imported in module.ScanVariables()) yield return imported;
		}
		if (!deep || Parent == null) yield break;
		foreach (Variable variable in Parent.ScanVariables()) yield return variable;
	}
}
