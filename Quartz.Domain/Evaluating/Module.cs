using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Module(string name, Scope location) : Container(name, location)
{
	public bool TryRegisterTemplate(string name, string[] generics, Tag? @base, TemplateBuilder builder)
	{
		return Location.TryRegisterTemplate(name, new Template(name, generics, @base, builder, Location));
	}

	public bool TryReadTemplate(string name, [NotNullWhen(true)] out Template? template, bool deep = true)
	{
		return Location.TryReadTemplate(name, out template, deep);
	}

	public bool TryRegisterClass(string name, Tag? @base, [NotNullWhen(true)] out Class? type)
	{
		type = new Class(new Tag(name), Location.GetSubscope(name), @base);
		if (Location.TryRegisterClass(name, type)) return true;
		type = null;
		return false;
	}

	public bool TryReadClass(Tag tag, [NotNullWhen(true)] out Class? type, bool deep = true)
	{
		return Location.TryReadClass(tag, out type, deep);
	}
}
