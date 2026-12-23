using System.Diagnostics.CodeAnalysis;

namespace Quartz.Domain.Evaluating;

public class Substitution(string name, Container parent) : Container(name, parent), IContainer<string, Class>
{
	public bool TryRegister(string name, Class type)
	{
		return Location.TryRegisterClass(name, type);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Class? type)
	{
		return Location.TryReadClass(new Tag(name), out type, false);
	}
}
