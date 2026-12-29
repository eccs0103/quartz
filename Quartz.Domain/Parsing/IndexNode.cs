using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class IndexNode(Node target, Node index, Range<Position> range) : Node(range)
{
	public Node Target { get; } = target;
	public Node Index { get; } = index;

	public override string ToString()
	{
		return $"{Format(Target, 7)}{Brackets.OpenBracket}{Index}{Brackets.CloseBracket}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
