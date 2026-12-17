using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class AssignmentNode(Node target, Node value, Range<Position> range) : Node(range)
{
	public Node Target { get; } = target;
	public Node Value { get; } = value;

	public override string ToString()
	{
		return $"{Target}: {Value}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
