using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Substitution(string name, Module parent) : Container(name, parent), IScope, IContainer<Tag, Class>
{
	public string Source => parent.Source;

	public bool TryRegister(string name, Class type)
	{
		return TryRegisterValue(name, Value.Type(type));
	}

	public bool TryRead(Tag tag, [NotNullWhen(true)] out Class? type)
	{
		return TryReadClass(tag, out type);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Template? template)
	{
		return TryReadValue(name, out template);
	}

	public IEnumerable<Variable> ScanVisible()
	{
		return ScanVariables().Concat(parent.ScanVisible());
	}
}
