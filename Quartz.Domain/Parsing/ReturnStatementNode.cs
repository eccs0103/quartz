using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class ReturnStatementNode(Node? value, Range<Position> range) : Node(range)
{
	public Node? Value { get; } = value;

	public override string ToString()
	{
		if (Value == null) return Keywords.Return;
		return $"{Keywords.Return} {Value}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
