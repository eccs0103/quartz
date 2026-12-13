using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate void TemplateBuilder(Class type, Class[] parameters, Scope scope);

public class Template(string name, string[] generics, string? @base, TemplateBuilder builder, Scope location) : Container(name, location)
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
		string? parent = @base;
		if (@base != null && Mangler.IsGeneric(@base, out string? template, out string[]? parameters))
		{
			IEnumerable<string> names = parameters.Select((parameter) =>
			{
				int index = Array.IndexOf(generics, parameter);
				if (index < 0) return parameter;
				return arguments[index].Name;
			});
			parent = Mangler.Generics(template, names);
		}
		Class type = new(name, scope, parent);
		builder.Invoke(type, arguments, scope);
		return type;
	}
}
