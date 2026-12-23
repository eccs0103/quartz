using System.Linq.Expressions;
using Quartz.Domain.Evaluating;

namespace Quartz.Application.Compiling;

internal class Constructor(Scope scope, Class type) : Body(scope, type)
{
	private static Expression<Func<Tag, Instance>> Root { get; } = tag => new Instance(tag);
	private ParameterExpression Slot { get; } = Expression.Variable(typeof(Instance));

	public override bool IsDeclared(string name)
	{
		return Type.Prototype.TryReadBase(out Class? parent) && parent.Prototype.TryRead(name, out Variable? _);
	}

	public override Typed Define(string name, Class type, Typed value)
	{
		// Not uniform: no Instance exists while compiling, and C# has no open-instance method group (same as Typed.WriteMember).
		Expression<Func<Tag, Value, Variable>> variable = (tag, content) => new Variable(name, tag, content, true);
		Expression registration = Expression.Call(Slot, nameof(Instance.TryRegister), [], Expression.Constant(name), Expression.Invoke(variable, Expression.Constant(type.Tag), value.Box()));
		return Statement(registration);
	}

	public Typed Build(Typed? parent, IEnumerable<Typed> data)
	{
		Slots.Add(Slot);
		Expression created = Expression.Invoke(Root, Expression.Constant(Type.Tag));
		if (parent != null) created = Expression.Call(parent.Box(), new Func<Tag, Instance>(Value.Null.Extend).Method, Expression.Constant(Type.Tag));
		Typed instance = new(Slot, Type, this);
		return Block([Statement(Expression.Assign(Slot, created)), .. data, Leave(instance)]);
	}
}
