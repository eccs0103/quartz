using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class InvocationNode(Node target, Node[] arguments, Range<Position> range) : Node(range)
{
	public Node Target { get; } = target;
	public Node[] Arguments { get; } = arguments;

	public override string ToString()
	{
		return $"{Format(Target, 7)}{Notation.Parameters(Arguments)}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
