using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class UnaryOperatorNode(IdentifierNode @operator, Node target, Range<Position> range) : OperatorNode(@operator, range)
{
	public Node Target { get; } = target;

	public override string ToString()
	{
		return $"{Operator}{Target}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
