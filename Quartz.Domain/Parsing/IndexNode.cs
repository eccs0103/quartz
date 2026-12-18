using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class IndexNode(Node target, Node index, Range<Position> range) : Node(range)
{
	public Node Target { get; } = target;
	public Node Index { get; } = index;

	public override string ToString()
	{
		return $"{Target}{Brackets.OpenBracket}{Index}{Brackets.CloseBracket}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
