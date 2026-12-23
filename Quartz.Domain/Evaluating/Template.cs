using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate void TemplateContent(Container container, Class type, Class[] arguments);

public class Template(string name, string[] generics, Tag? @base, TemplateContent content, Container parent) : Container(name, parent)
{
	private Dictionary<Tag, Class> Variants { get; } = [];

	public bool Accepts(int count)
	{
		return generics.Length == count;
	}

	public bool Extends(string template)
	{
		return @base != null && @base.Symbol == template;
	}

	public Class Assemble(Tag tag, Class[] arguments, Range<Position> range)
	{
		if (arguments.Length != generics.Length) throw new ArgumentCountIssue(Name, generics.Length, arguments.Length, range);
		// One class per argument classes: a template read from the script and from its own module must be the same class, or its data is "not accessible" from itself.
		if (Variants.TryGetValue(tag, out Class? known)) return known;
		Substitution container = new(tag.Name, this);
		for (int index = 0; index < generics.Length; index++)
		{
			if (!container.TryRegister(generics[index], arguments[index])) throw new SymbolAlreadyDeclaredIssue(generics[index], ~Position.Zero);
		}
		Class type = new(tag, @base, container);
		// Registered before building: a template that names itself (Node<C> holding Nullable<Node<C>>) must find this class, not assemble it again.
		Variants.Add(tag, type);
		content.Invoke(container, type, arguments);
		return type;
	}
}
