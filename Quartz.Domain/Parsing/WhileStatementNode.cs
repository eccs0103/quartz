using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class WhileStatementNode(Node condition, Node body, Range<Position> range) : Node(range)
{
	public Node Condition { get; } = condition;
	public Node Body { get; } = body;

	public override string ToString()
	{
		return $"{Keywords.While} {Brackets.OpenParenthesis}{Condition}{Brackets.CloseParenthesis} {Body}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
