using System.Linq.Expressions;
using Quartz.Domain.Evaluating;

namespace Quartz.Application.Compiling;

internal class Constructor(Module scope, Class type) : Body(scope, type, type.Tag)
{
	private static Expression<Func<string, Instance>> Root { get; } = name => new Instance(name, null);
	private ParameterExpression Slot { get; } = Expression.Variable(typeof(Instance));

	public override bool IsDeclared(string name)
	{
		return Type.Base != null && Type.Base.Prototype.TryRead(name, out Variable? _);
	}

	public override Typed Define(string name, Class type, Typed value)
	{
		// Not uniform: no Instance exists while compiling, and C# has no open-instance method group (same as Typed.WriteMember).
		Expression<Func<Tag, Value, Variable>> variable = (tag, content) => new Variable(name, tag, content, true);
		Expression registration = Expression.Call(Slot, nameof(Instance.TryRegister), [], Expression.Constant(name), Expression.Invoke(variable, Expression.Constant(type.Tag), value.Box()));
		return Emitter.Statement(registration);
	}

	public Typed Build(Typed? parent, IEnumerable<Typed> data)
	{
		Expression created = Expression.Invoke(Root, Expression.Constant(Type.Name));
		if (parent != null) created = Expression.Call(parent.Box(), new Func<string, Instance>(Value.Null.Extend).Method, Expression.Constant(Type.Name));
		Typed instance = new(Expression.Call(new Func<Tag, Instance, Value>(Value.Instance).Method, Expression.Constant(Type.Tag), Slot), Type, Emitter);
		return Emitter.Statement(Expression.Block([Slot], [Expression.Assign(Slot, created), .. data.Select(item => item.Content), Leave(instance).Content]));
	}
}
