using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal delegate void ClassConfigurator(ClassBuilder type, Class[] generics);

internal class ModuleBuilder(Module module)
{
	public void DeclareClass(string name, string[] generics, string? @base, Type representation, ClassConfigurator configurator)
	{
		if (generics.Length > 0)
		{
			void TemplateConstructor(Class type, Class[] parameters)
			{
				type.Represent(representation);
				configurator.Invoke(new ClassBuilder(type), parameters);
			}
			if (!module.TryRegisterTemplate(name, generics, @base, TemplateConstructor)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
			return;
		}

		if (!module.TryRegisterClass(name, @base, out Class? type)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
		type.Represent(representation);
		configurator.Invoke(new ClassBuilder(type), []);
	}
}
