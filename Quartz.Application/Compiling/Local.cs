using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Compiling;

internal class Local(Expression slot, Class type)
{
	public Expression Slot { get; } = slot;
	private Class Type { get; } = type;

	public Typed Read(Emitter emitter)
	{
		return new Typed(Slot, Type, emitter);
	}

	public Typed Initialize(Typed value)
	{
		return new Typed(Expression.Assign(Slot, value.Represent(Slot.Type)), Type, value.Emitter);
	}

	public virtual Typed Write(Typed value, Range<Position> range)
	{
		Typed accepted = value.Expect(Type.Tag, range);
		return value.Emitter.Statement(Expression.Assign(Slot, accepted.Content));
	}
}
