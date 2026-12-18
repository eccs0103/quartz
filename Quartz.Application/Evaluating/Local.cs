using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal class Local(ParameterExpression slot, Class type)
{
	private ParameterExpression Slot { get; } = slot;
	private Class Type { get; } = type;

	public Typed Read(Frame frame)
	{
		return new Typed(Slot, Type, frame);
	}

	public Typed Initialize(Typed value)
	{
		return new Typed(Expression.Assign(Slot, value.Represent(Slot.Type)), Type, value.Frame);
	}

	public virtual Typed Write(Typed value, Range<Position> range)
	{
		Typed accepted = value.Expect(Type.Name, range);
		return value.Frame.Statement(Expression.Assign(Slot, accepted.Content));
	}
}

internal class ReadOnlyLocal(ParameterExpression slot, Class type, string name) : Local(slot, type)
{
	public override Typed Write(Typed value, Range<Position> range)
	{
		return value.Fail(new ImmutableAssignmentIssue(name, range));
	}
}
