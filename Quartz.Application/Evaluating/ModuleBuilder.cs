using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal delegate void ClassConfigurator(ClassBuilder type, Class[] generics);

internal class ModuleBuilder(Module module)
{
	public void DeclareClass(string name, string[] generics, Parameter[] parameters, Tag? @base, Type representation, ClassConfigurator configurator)
	{
		void Configure(IScope scope, Class type, Class[] arguments)
		{
			configurator.Invoke(new ClassBuilder(scope, type, parameters), arguments);
		}

		if (generics.Length > 0)
		{
			Template template = new(name, @base, representation, Configure, module);
			foreach (string generic in generics)
			{
				if (!template.TryRegister(generic, new Variable(generic, Tag.Type, Value.Null, false))) throw new SymbolAlreadyDeclaredIssue(generic, ~Position.Zero);
			}
			if (!module.TryRegister(name, template)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
			return;
		}
		Class type = new(new Tag(name), @base, representation, module);
		if (!module.TryRegister(name, type)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
		Configure(module, type, []);
	}
}
