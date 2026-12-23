using System.Linq.Expressions;
using Quartz.Domain.Evaluating;

namespace Quartz.Application.Compiling;

internal class Constructor(IScope scope, Class type) : Body(scope, type)
{
	private static Expression<Func<Tag, InstanceValue>> Root { get; } = tag => new InstanceValue(tag);
	private ParameterExpression Slot { get; } = Expression.Variable(typeof(InstanceValue));

	public override bool IsDeclared(string name)
	{
		return Type.Base != null && Type.Base.Prototype.TryRead(name, out Variable? _);
	}

	public override Typed Define(string name, Class type, Typed value)
	{
		// Not uniform: no Instance exists while compiling, and C# has no open-instance method group (same as Typed.WriteMember).
		Expression<Func<Tag, Value, Variable>> variable = (tag, content) => new Variable(name, tag, content, true);
		Expression registration = Expression.Call(Expression.Property(Slot, nameof(InstanceValue.Instance)), nameof(Instance.TryRegister), [], Expression.Constant(name), Expression.Invoke(variable, Expression.Constant(type.Tag), value.Box()));
		return Statement(registration);
	}

	public Typed Build(Typed? parent, IEnumerable<Typed> data)
	{
		Slots.Add(Slot);
		Expression created = Expression.Invoke(Root, Expression.Constant(Type.Tag));
		if (parent != null) created = Expression.Call(parent.Box(), new Func<Tag, InstanceValue>(Value.Null.Extend).Method, Expression.Constant(Type.Tag));
		Typed instance = new(Slot, Type, this);
		return Block([Statement(Expression.Assign(Slot, created)), .. data, Leave(instance)]);
	}
}
