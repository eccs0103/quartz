using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Module(string name, Module? parent) : Container(name, parent), IContainer<string, Module>, IContainer<string, Template>, IContainer<string, Class>
{
	public override string Source => Name;

	public bool TryRegister(string name, Module module)
	{
		return Location.TryRegisterModule(name, module);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Module? module)
	{
		return Location.TryReadModule(name, out module, false);
	}

	public bool TryRegister(string name, Template template)
	{
		return Location.TryRegisterTemplate(name, template);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Template? template)
	{
		return Location.TryReadTemplate(name, out template, false);
	}

	public bool TryRegister(string name, Class type)
	{
		return Location.TryRegisterClass(name, type);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Class? type)
	{
		return Location.TryReadClass(new Tag(name), out type, false);
	}
}
