using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal delegate void ClassConfigurator(ClassBuilder type, Class[] generics);

internal class ModuleBuilder(Module module)
{
	public void DeclareClass(string name, string[] generics, string? @base, Type representation, ClassConfigurator configurator)
	{
		Expression<Func<Value, Value>> identity = static value => value;
		if (generics.Length > 0)
		{
			void TemplateConstructor(Class type, Class[] parameters)
			{
				type.Represent(representation);
				type.Constructor.TryRegisterOperation(new NativeOperation([new Parameter("value", type.Name)], type.Name, identity));
				configurator.Invoke(new ClassBuilder(type), parameters);
			}
			if (!module.TryRegisterTemplate(name, generics, @base, TemplateConstructor)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
			return;
		}

		if (!module.TryRegisterClass(name, @base, out Class? type)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
		type.Represent(representation);
		Expression<Func<Value>> root = () => new Instance(name, new Scope(name));
		Operation constructor = new NativeOperation([new Parameter("value", name)], name, identity);
		if (@base == null) constructor = new NativeOperation([], name, root);
		type.Constructor.TryRegisterOperation(constructor);
		configurator.Invoke(new ClassBuilder(type), []);
	}
}
