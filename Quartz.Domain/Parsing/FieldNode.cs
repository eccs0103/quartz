using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class FieldNode(Node target, IdentifierNode member, Range<Position> range) : Node(range)
{
	public Node Target { get; } = target;
	public IdentifierNode Member { get; } = member;

	public override string ToString()
	{
		return $"{Format(Target, 7)}{Operators.Dot}{Member}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
