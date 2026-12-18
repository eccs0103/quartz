using Quartz.Domain.Evaluating;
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
		if (Else == null) return $"{Keywords.If} {Brackets.OpenParen}{Condition}{Brackets.CloseParen} {Then}";
		return $"{Keywords.If} {Brackets.OpenParen}{Condition}{Brackets.CloseParen} {Then} {Keywords.Else} {Else}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
