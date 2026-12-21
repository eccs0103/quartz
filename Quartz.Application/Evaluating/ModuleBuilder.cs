using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal delegate void ClassConfigurator(ClassBuilder type, Class[] generics);

internal class ModuleBuilder(Module module)
{
	public void DeclareClass(string name, string[] generics, Parameter[] parameters, Tag? @base, Type representation, ClassConfigurator configurator)
	{
		Expression<Func<Value, Value>> identity = static value => value;
		if (generics.Length > 0)
		{
			void TemplateConstructor(Class type, Scope scope)
			{
				type.Represent(representation);
				Tag tag = type.Tag;
				Expression<Func<Value>> root = () => new Instance(tag, new Scope(name));
				Operation constructor = new NativeOperation([], tag, root);
				Parameter[] formals = [.. parameters.Select(parameter => new Parameter(parameter.Name, scope.TryReadClass(parameter.Type, out Class? known) ? known.Tag : throw new SymbolNotFoundIssue(parameter.Type.Name, "Type class", ~Position.Zero)))];
				if (formals.Length > 0) constructor = new NativeOperation(formals, tag, identity);
				type.Constructor.TryRegisterOperation(constructor);
				Class[] arguments = [.. generics.Select(generic => scope.TryReadClass(new Tag(generic), out Class? argument, false) ? argument : throw new SymbolNotFoundIssue(generic, "Type class", ~Position.Zero))];
				configurator.Invoke(new ClassBuilder(type), arguments);
			}
			if (!module.TryRegisterTemplate(name, generics, @base, TemplateConstructor)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
			return;
		}

		if (!module.TryRegisterClass(name, @base, out Class? type)) throw new SymbolAlreadyDeclaredIssue(name, ~Position.Zero);
		type.Represent(representation);
		Tag tag = type.Tag;
		Expression<Func<Value>> root = () => new Instance(tag, new Scope(name));
		Operation constructor = new NativeOperation([], tag, root);
		if (parameters.Length > 0) constructor = new NativeOperation(parameters, tag, identity);
		type.Constructor.TryRegisterOperation(constructor);
		configurator.Invoke(new ClassBuilder(type), []);
	}
}
