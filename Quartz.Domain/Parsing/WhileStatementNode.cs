using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class WhileStatementNode(Node condition, Node body, Range<Position> range) : Node(range)
{
	public Node Condition { get; } = condition;
	public Node Body { get; } = body;

	public override string ToString()
	{
		return $"{Keywords.While} {Brackets.OpenParen}{Condition}{Brackets.CloseParen} {Body}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
