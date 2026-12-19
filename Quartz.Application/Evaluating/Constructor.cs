using System.Linq.Expressions;
using Quartz.Domain.Evaluating;

namespace Quartz.Application.Evaluating;

internal class Constructor(Scope scope, Class owner) : Body(scope, owner)
{
	private static Expression<Func<Tag, Instance>> Root { get; } = tag => new Instance(tag, new Scope(tag.Name));
	private ParameterExpression Slot { get; } = Expression.Variable(typeof(Instance));

	public override bool IsDeclared(string name)
	{
		return Owner.TryReadData(name, out Class? declaring) && declaring != Owner;
	}

	public override Typed Define(string name, Class type, Typed value)
	{
		Expression data = Expression.Property(Slot, nameof(Instance.Data));
		Expression registration = Expression.Call(data, new Func<string, Tag, Value, bool, bool>(Scope.TryRegisterVariable).Method, Expression.Constant(name), Expression.Constant(type.Tag), value.Box(), Expression.Constant(true));
		return Statement(registration);
	}

	public Typed Build(Typed? parent, IEnumerable<Typed> data)
	{
		Slots.Add(Slot);
		Expression created = Expression.Invoke(Root, Expression.Constant(Owner.Tag));
		if (parent != null) created = Expression.Call(parent.Box(), new Func<Tag, Instance>(Value.Null.Extend).Method, Expression.Constant(Owner.Tag));
		Typed instance = new(Slot, Owner, this);
		return Block([Statement(Expression.Assign(Slot, created)), .. data, Leave(instance)]);
	}
}
