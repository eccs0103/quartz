using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Evaluating;

public delegate void TemplateBuilder(Class type, Class[] parameters, Scope scope);

public class Template(string name, string[] generics, TemplateBuilder builder, Scope location) : Container(name, location)
{
	public bool Accepts(int count)
	{
		return generics.Length == count;
	}

	public Class Assemble(string name, Class[] arguments, Range<Position> range)
	{
		if (arguments.Length != generics.Length) throw new ArgumentCountIssue(Name, generics.Length, arguments.Length, range);
		Scope scope = Location.GetSubscope(name);
		for (int index = 0; index < generics.Length; index++)
		{
			if (!scope.TryRegisterClass(generics[index], arguments[index])) throw new SymbolAlreadyDeclaredIssue(generics[index], ~Position.Zero);
		}
		Class type = new(name, scope, Types.Any);
		builder.Invoke(type, arguments, scope);
		return type;
	}
}
