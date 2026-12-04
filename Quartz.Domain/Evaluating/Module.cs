using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Module(string name, Scope location) : Container(name, location)
{
	public bool TryRegisterTemplate(Template template)
	{
		return Location.TryRegisterTemplate(template.Name, template);
	}

	public bool TryReadTemplate(string name, [NotNullWhen(true)] out Template? template, bool deep = true)
	{
		return Location.TryReadTemplate(name, out template, deep);
	}

	public bool TryRegisterClass(Class type)
	{
		return Location.TryRegisterClass(type.Name, type);
	}

	public bool TryReadClass(string name, [NotNullWhen(true)] out Class? type, bool deep = true)
	{
		return Location.TryReadClass(name, out type, deep);
	}

	public IEnumerable<Container> ReadTypes()
	{
		return Location.ScanVariables(false).Select(variable => variable.Value.Content).OfType<Container>();
	}
}
