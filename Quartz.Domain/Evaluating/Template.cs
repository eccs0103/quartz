using System.Diagnostics.CodeAnalysis;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate void TemplateContent(IScope scope, Class type, Class[] arguments);

public class Template(string name, Tag? @base, Type representation, TemplateContent content, Module module) : Container(name, new Lazy<Container?>(() => null)), IContainer<string, Variable>
{
	public Tag? Base { get; } = @base;
	public string Source => module.Source;
	private Substitution Variants { get; } = new(name, module);

	public bool TryRegister(string name, Variable variable)
	{
		return TryRegisterVariable(name, variable);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Variable? variable)
	{
		return TryReadVariable(name, out variable);
	}

	public Class Assemble(Tag tag, Class[] arguments, Range<Position> range)
	{
		int count = ScanVariables().Count();
		if (count != arguments.Length) throw new ArgumentCountIssue(Name, count, arguments.Length, range);
		// One class per argument classes: a template read from the script and from its own module must be the same class, or its data is "not accessible" from itself.
		string key = Notation.List(arguments.Select(argument => argument.Id));
		if (Variants.TryRead(new Tag(key), out Class? known)) return known;
		Substitution scope = new(tag.Name, module);
		foreach ((Variable generic, Class argument) in ScanVariables().Zip(arguments)) scope.TryRegister(generic.Name, argument);
		Class type = new(tag, Base, representation, scope);
		// Registered before building: a template that names itself (Node<C> holding Nullable<Node<C>>) must find this class, not assemble it again.
		Variants.TryRegister(key, type);
		content.Invoke(scope, type, arguments);
		return type;
	}
}
