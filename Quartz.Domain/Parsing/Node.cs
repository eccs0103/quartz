using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public abstract class Node(Range<Position> range)
{
	public Range<Position> Range { get; } = range;
	public abstract TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context);
}
