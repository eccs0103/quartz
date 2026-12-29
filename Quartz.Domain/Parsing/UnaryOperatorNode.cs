using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class UnaryOperatorNode(IdentifierNode @operator, Node target, Range<Position> range) : OperatorNode(@operator, range)
{
	public Node Target { get; } = target;

	protected override int Strength => 6;

	public override string ToString()
	{
		return $"{Operator}{Format(Target, 7)}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
