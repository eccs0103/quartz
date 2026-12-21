using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate void TemplateContent(Class type, Scope scope);

public class Template(string name, string[] generics, Tag? @base, TemplateContent content, Scope location) : Container(name, location)
{
	private Dictionary<Tag, Class> Variants { get; } = [];

	public bool Accepts(int count)
	{
		return generics.Length == count;
	}

	public bool Extends(string template)
	{
		return @base != null && @base.Template == template;
	}

	public Class Assemble(Tag tag, Class[] arguments, Scope registry, Range<Position> range)
	{
		if (arguments.Length != generics.Length) throw new ArgumentCountIssue(Name, generics.Length, arguments.Length, range);
		// One class per argument classes: a template read from the script and from its own module must be the same class, or its data is "not accessible" from itself.
		if (Variants.TryGetValue(tag, out Class? known))
		{
			registry.TryRegisterClass(tag.Name, known);
			return known;
		}
		Scope scope = Location.GetSubscope(tag.Name);
		for (int index = 0; index < generics.Length; index++)
		{
			if (!scope.TryRegisterClass(generics[index], arguments[index])) throw new SymbolAlreadyDeclaredIssue(generics[index], ~Position.Zero);
		}
		Class type = new(tag, scope, @base);
		// Registered before building: a template that names itself (Node<C> holding Nullable<Node<C>>) must find this class, not assemble it again.
		if (!registry.TryRegisterClass(tag.Name, type)) throw new SymbolAlreadyDeclaredIssue(tag.Name, range);
		Variants.Add(tag, type);
		content.Invoke(type, scope);
		return type;
	}
}
