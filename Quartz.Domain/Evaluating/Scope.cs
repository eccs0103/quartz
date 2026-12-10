using System.Diagnostics.CodeAnalysis;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public class Scope
{
	private Dictionary<string, Variable> Variables { get; } = [];
	public string Name { get; }
	private Scope? Parent { get; }
	private string Path => DeterminePath(Parent, Name);

	private Scope(string name, Scope? parent)
	{
		Name = name;
		Parent = parent;
	}

	public Scope(string name) : this(name, null)
	{
	}

	public Scope GetSubscope(string name)
	{
		return new Scope(name, this);
	}

	private static string DeterminePath(Scope? parent, string name)
	{
		if (parent == null) return name;
		return $"{parent.Path}.{name}";
	}

	public override string ToString()
	{
		return $"<{Path}>";
	}

	public bool TryRegisterVariable(string name, string tag, Value value, bool mutable = false)
	{
		return Variables.TryAdd(name, new Variable(name, tag, value, mutable));
	}

	public bool TryRegisterClass(string name, Class type)
	{
		return TryRegisterVariable(name, Types.Type, new Value<Class>(Types.Type, type));
	}

	public bool TryRegisterTemplate(string name, Template template)
	{
		return TryRegisterVariable(name, Types.Template, new Value<Template>(Types.Template, template));
	}

	public bool TryRegisterOperator(string name, Operator @operator)
	{
		return TryRegisterVariable(name, Types.Function, new Value<Operator>(Types.Function, @operator));
	}

	public bool TryRegisterOperation(string name, Operation operation)
	{
		return TryRegisterVariable(name, Types.Function, new Value<Operation>(Types.Function, operation));
	}

	public bool TryRegisterOverload(string name, Operation operation)
	{
		if (!TryReadOperator(name, out Operator? @operator, false))
		{
			@operator = new Operator(name, GetSubscope(name));
			if (!TryRegisterOperator(name, @operator)) return false;
		}
		return @operator.TryRegisterOperation(operation);
	}

	public bool TryReadVariable(string name, [NotNullWhen(true)] out Variable? variable, bool deep = true)
	{
		if (Variables.TryGetValue(name, out variable)) return true;
		if (deep && Parent != null && Parent.TryReadVariable(name, out variable)) return true;
		if (Mangler.IsGeneric(name, out string? template, out string[]? parameters) && TryReadTemplate(template, out Template? definition, deep))
		{
			Class[] arguments = new Class[parameters.Length];
			for (int index = 0; index < parameters.Length; index++)
			{
				if (!TryReadClass(parameters[index], out Class? generic, deep))
				{
					variable = null;
					return false;
				}
				arguments[index] = generic;
			}
			if (!definition.Accepts(arguments.Length))
			{
				variable = null;
				return false;
			}
			Class type = definition.Assemble(name, arguments, ~Position.Zero);
			if (TryRegisterClass(name, type) && TryReadVariable(name, out variable, false)) return true;
			variable = null;
			return false;
		}
		variable = null;
		return false;
	}

	public bool TryReadClass(string name, [NotNullWhen(true)] out Class? type, bool deep = true)
	{
		if (TryReadVariable(name, out Variable? variable, deep) && variable.Value is Value<Class> typed)
		{
			type = typed.Content;
			return true;
		}
		type = null;
		return false;
	}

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
		}
		if (!deep || Parent == null) yield break;
		foreach (Variable variable in Parent.ScanVariables())
		{
			yield return variable;
		}
	}
}
