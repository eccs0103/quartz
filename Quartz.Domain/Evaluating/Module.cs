using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Module(string name, Module? parent) : Container(name, parent)
{
	public override string Source => Name;

	public bool TryRegisterModule(string name, Module module)
	{
		return Location.TryRegisterModule(name, module);
	}

	public bool TryReadModule(string name, [NotNullWhen(true)] out Module? module, bool deep = true)
	{
		return Location.TryReadModule(name, out module, deep);
	}

	public bool TryRegisterTemplate(string name, Template template)
	{
		return Location.TryRegisterTemplate(name, template);
	}

	public bool TryReadTemplate(string name, [NotNullWhen(true)] out Template? template, bool deep = true)
	{
		return Location.TryReadTemplate(name, out template, deep);
	}

	public bool TryRegisterClass(string name, Class type)
	{
		return Location.TryRegisterClass(name, type);
	}

	public bool TryReadClass(Tag tag, [NotNullWhen(true)] out Class? type, bool deep = true)
	{
		return Location.TryReadClass(tag, out type, deep);
	}

	public IEnumerable<Variable> ScanVariables()
	{
		return Location.ScanVariables(false);
	}
}
