using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate void TemplateBuilder(Class type, Class[] parameters);

public class Template(string name, string[] generics, Tag? @base, TemplateBuilder builder, Scope location) : Container(name, location)
{
	public bool Accepts(int count)
	{
		return generics.Length == count;
	}

	public bool Extends(string template)
	{
		return @base != null && @base.Template == template;
	}

	public Class Assemble(Tag tag, Class[] arguments, Range<Position> range)
	{
		if (arguments.Length != generics.Length) throw new ArgumentCountIssue(Name, generics.Length, arguments.Length, range);
		Scope scope = Location.GetSubscope(tag.Name);
		for (int index = 0; index < generics.Length; index++)
		{
			if (!scope.TryRegisterClass(generics[index], arguments[index])) throw new SymbolAlreadyDeclaredIssue(generics[index], ~Position.Zero);
		}
		Class type = new(tag, scope, @base?.Substitute(generics, [.. arguments.Select(argument => argument.Tag)]));
		builder.Invoke(type, arguments);
		return type;
	}
}
