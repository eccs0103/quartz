using System.Diagnostics.CodeAnalysis;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class Module(string name, string source, Module? parent) : Container<string, Variable>(name, new Lazy<Layer<string, Variable>?>(parent?.Items)), IRegistry<string, Module>, IRegistry<string, Template>, IRegistry<Tag, Class>
{
	public string Source { get; } = source;

	public Module(string name, Module? parent) : this(name, name, parent)
	{
	}

	public bool TryRegister(string name, Module module)
	{
		return Items.TryRegister(name, new Variable(name, Value.Module(module)));
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Module? module)
	{
		module = null;
		return Items.TryRead(name, out Variable? variable) && variable.TryRead(out module);
	}

	public bool TryRegister(string name, Template template)
	{
		return Items.TryRegister(name, new Variable(name, Value.Template(template)));
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Template? template)
	{
		template = null;
		return Items.TryRead(name, out Variable? variable) && variable.TryRead(out template);
	}

	public bool TryRegister(Tag tag, Class type)
	{
		return Items.TryRegister(tag.Name, new Variable(tag.Name, Value.Type(type)));
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Class? type)
	{
		type = tag.Class;
		if (type != null || Items.TryRead(tag.Name, out Variable? variable) && variable.TryRead(out type)) return true;
		if (!TryRead(tag.Symbol, out Template? template)) return false;
		Class[] arguments = new Class[tag.Arguments.Length];
		for (int index = 0; index < arguments.Length; index++)
		{
			if (!TryRead(tag.Arguments[index], out Class? argument)) return false;
			arguments[index] = argument;
		}
		if (template.Generics.Length != arguments.Length) return false;
		// Named after the argument classes, never re-read by name: inside MutableArray<Nullable<C>> the name C means Nullable<C>, so reading Nullable<C> again there never ends.
		type = template.Assemble(new Tag(tag.Symbol, [.. arguments.Select(argument => argument.Tag)]), arguments, ~Position.Zero);
		return true;
	}

	// Not simplified: speed assumes a type has no children until the program declares one (owner, 2026-12-17: a compromise chosen over boxing every type). If this ever misbehaves, every type goes back to open and boxed; no type is ever refused as a base.
	public bool IsExtended(Class type)
	{
		IEnumerable<Variable> imported = this.Select(variable => variable.Value.Content).OfType<Module>().SelectMany(module => module);
		foreach (Variable variable in this.Concat(imported))
		{
			if (variable.Value.Content is Class other && other != type && other.Inherits(type)) return true;
			if (variable.Value.Content is Template template && template.Base?.Symbol == type.Tag.Symbol) return true;
		}
		return parent != null && parent.IsExtended(type);
	}
}
