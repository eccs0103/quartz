using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class ReturnNode(Node? value, Range<Position> range) : Node(range)
{
	public Node? Value { get; } = value;

	public override string ToString()
	{
		if (Value == null) return Keywords.Return;
		return $"{Keywords.Return} {Value}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
