using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class ThrowStatementNode(Node value, Range<Position> range) : Node(range)
{
	public Node Value { get; } = value;

	public override string ToString()
	{
		return $"{Keywords.Throw} {Value}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
