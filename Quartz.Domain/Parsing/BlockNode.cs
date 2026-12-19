using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class BlockNode(Node[] statements, Range<Position> range) : Node(range)
{
	public Node[] Statements { get; } = statements;

	public override string ToString()
	{
		return Notation.Block(Statements, "  ");
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
