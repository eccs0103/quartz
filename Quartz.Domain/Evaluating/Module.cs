using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Module(string name, Module? parent) : Container(name, parent), IScope, IContainer<string, Module>, IContainer<string, Template>, IContainer<Tag, Class>
{
	public string Source => Name;

	public bool TryRegister(string name, Module module)
	{
		return TryRegisterValue(name, Value.Module(module));
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Module? module)
	{
		return TryReadValue(name, out module);
	}

	public bool TryRegister(string name, Template template)
	{
		return TryRegisterValue(name, Value.Template(template));
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Template? template)
	{
		return TryReadValue(name, out template);
	}

	public bool TryRegister(string name, Class type)
	{
		return TryRegisterValue(name, Value.Type(type));
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Class? type)
	{
		return TryReadClass(tag, out type);
	}

	public IEnumerable<Variable> ScanVisible()
	{
		IEnumerable<Variable> imported = ScanVariables().Select(variable => variable.Value.Content).OfType<Module>().SelectMany(module => module.ScanVariables());
		IEnumerable<Variable> visible = ScanVariables().Concat(imported);
		if (parent == null) return visible;
		return visible.Concat(parent.ScanVisible());
	}
}
