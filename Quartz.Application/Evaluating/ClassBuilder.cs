using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal class ClassBuilder : MemberBuilder<Prototype>
{
	public MemberBuilder<Class> Static { get; }

	public ClassBuilder(Module scope, Class type, Parameter[] parameters) : base(type.Prototype, type.Tag)
	{
		Static = new(type, Tag.Type);
		Tag tag = type.Tag;
		Func<Value> create = () =>
		{
			Instance instance = new(tag.Name, null);
			foreach (Variable data in type.Prototype.Where(variable => !variable.TryRead(out Operator? _))) instance.TryRegister(data.Name, new Variable(data.Name, data.Tag, data.Value, true));
			return Value.Instance(tag, instance);
		};
		Expression<Func<Value>> root = () => create.Invoke();
		Expression<Func<Value, Value>> identity = static value => value;
		Operation constructor = new NativeOperation([], tag, root);
		Parameter[] formals = [.. parameters.Select(parameter => new Parameter(parameter.Name, scope.TryRead(parameter.Tag, out Class? known) ? known.Tag : throw new SymbolNotFoundIssue(parameter.Tag.Name, Types.Type, ~Position.Zero)))];
		if (formals.Length > 0) constructor = new NativeOperation(formals, tag, identity);
		type.Constructor.TryRegister(new Tag(constructor.Name), constructor);
	}
}
