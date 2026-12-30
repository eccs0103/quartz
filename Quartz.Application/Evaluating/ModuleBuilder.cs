using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal delegate void ClassConfigurator(ClassBuilder type, Class[] generics);

internal class ModuleBuilder(Module module)
{
	public void DeclareClass(string name, string[] generics, Parameter[] parameters, Tag? @base, Type representation, ClassConfigurator configurator)
	{
		if (generics.Length > 0)
		{
			Template template = new(name, generics, @base, representation, (scope, type1, arguments) => configurator.Invoke(new ClassBuilder(scope, type1, parameters), arguments), module);
			if (!module.TryRegister(name, template)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
			return;
		}
		Class type2 = new(new Tag(name), @base, representation, module);
		if (!module.TryRegister(new Tag(name), type2)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
		configurator.Invoke(new ClassBuilder(module, type2, parameters), []);
	}
}
