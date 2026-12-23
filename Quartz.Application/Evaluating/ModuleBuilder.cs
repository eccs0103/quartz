using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal delegate void ClassConfigurator(ClassBuilder type, Class[] generics);

internal class ModuleBuilder(Module module)
{
	public void DeclareClass(string name, string[] generics, Parameter[] parameters, Tag? @base, Type representation, ClassConfigurator configurator)
	{
		void Configure(Container container, Class type, Class[] arguments)
		{
			type.Represent(representation);
			configurator.Invoke(new ClassBuilder(container, type, parameters), arguments);
		}

		if (generics.Length > 0)
		{
			if (!module.TryRegister(name, new Template(name, generics, @base, Configure, module))) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
			return;
		}
		Class type = new(new Tag(name), @base, module);
		if (!module.TryRegister(name, type)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
		Configure(module, type, []);
	}
}
