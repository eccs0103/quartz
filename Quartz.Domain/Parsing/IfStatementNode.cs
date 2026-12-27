using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class IfStatementNode(Node condition, Node then, Node? @else, Range<Position> range) : Node(range)
{
	public Node Condition { get; } = condition;
	public Node Then { get; } = then;
	public Node? Else { get; } = @else;

	public override string ToString()
	{
		if (Else == null) return $"{Keywords.If} {Brackets.OpenParenthesis}{Condition}{Brackets.CloseParenthesis} {Then}";
		return $"{Keywords.If} {Brackets.OpenParenthesis}{Condition}{Brackets.CloseParenthesis} {Then} {Keywords.Else} {Else}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
