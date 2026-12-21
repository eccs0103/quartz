using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal delegate void ClassConfigurator(ClassBuilder type, Class[] generics);

internal class ModuleBuilder(Module module)
{
	public void DeclareClass(string name, string[] generics, Tag? @base, Type representation, ClassConfigurator configurator)
	{
		Expression<Func<Value, Value>> identity = static value => value;
		if (generics.Length > 0)
		{
			void TemplateConstructor(Class type, Scope scope)
			{
				type.Represent(representation);
				type.Constructor.TryRegisterOperation(new NativeOperation([new Parameter("value", type.Tag)], type.Tag, identity));
				Class[] parameters = [.. generics.Select(generic => scope.TryReadClass(new Tag(generic), out Class? argument, false) ? argument : throw new SymbolNotFoundIssue(generic, "Type class", ~Position.Zero))];
				configurator.Invoke(new ClassBuilder(type), parameters);
			}
			if (!module.TryRegisterTemplate(name, generics, @base, TemplateConstructor)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
			return;
		}

		if (!module.TryRegisterClass(name, @base, out Class? type)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
		type.Represent(representation);
		Tag tag = type.Tag;
		Expression<Func<Value>> root = () => new Instance(tag, new Scope(name));
		Operation constructor = new NativeOperation([new Parameter("value", tag)], tag, identity);
		if (@base == null) constructor = new NativeOperation([], tag, root);
		type.Constructor.TryRegisterOperation(constructor);
		configurator.Invoke(new ClassBuilder(type), []);
	}
}
