using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public abstract class Node(Range<Position> range)
{
	public Range<Position> RangePosition { get; } = range;
	public abstract TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context);
}
