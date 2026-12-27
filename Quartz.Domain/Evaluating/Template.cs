using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate void TemplateContent(Module scope, Class type, Class[] arguments);

public class Template(string name, string[] generics, Tag? @base, Type representation, TemplateContent content, Module module) : Container<Tag, Class>(name)
{
	public string[] Generics { get; } = generics;
	public Tag? Base { get; } = @base;
	public string Source => module.Source;

	public Class Assemble(Tag tag, Class[] arguments, Range<Position> range)
	{
		if (Generics.Length != arguments.Length) throw new ArgumentCountIssue(Name, Generics.Length, arguments.Length, range);
		// One class per argument classes: a template read from the script and from its own module must be the same class, or its data is "not accessible" from itself.
		if (Items.TryRead(tag, out Class? known)) return known;
		Module scope = new(tag.Name, Source, module);
		foreach ((string generic, Class argument) in Generics.Zip(arguments)) scope.TryRegister(new Tag(generic), argument);
		Class type = new(tag, Base, representation, scope);
		// Registered before building: a template that names itself (Node<C> holding Nullable<Node<C>>) must find this class, not assemble it again.
		Items.TryRegister(tag, type);
		content.Invoke(scope, type, arguments);
		return type;
	}
}
