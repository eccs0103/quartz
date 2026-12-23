using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal delegate void ClassConfigurator(ClassBuilder type, Class[] generics);

internal class ModuleBuilder(Module module)
{
	public void DeclareClass(string name, string[] generics, Parameter[] parameters, Tag? @base, Type representation, ClassConfigurator configurator)
	{
		void Configure(Class type)
		{
			type.Represent(representation);
			Class[] arguments = [.. generics.Select(generic => type.TryReadClass(new Tag(generic), out Class? argument, false) ? argument : throw new SymbolNotFoundIssue(generic, "Type class", ~Position.Zero))];
			configurator.Invoke(new ClassBuilder(type, parameters), arguments);
		}

		if (generics.Length > 0)
		{
			if (!module.TryRegisterTemplate(name, new Template(name, generics, @base, Configure, module))) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
			return;
		}
		Class type = new(new Tag(name), @base, module);
		if (!module.TryRegisterClass(name, type)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
		Configure(type);
	}
}
