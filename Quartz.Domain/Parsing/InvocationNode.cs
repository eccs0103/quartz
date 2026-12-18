using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class InvocationNode(Node target, Node[] arguments, Range<Position> range) : Node(range)
{
	public Node Target { get; } = target;
	public Node[] Arguments { get; } = arguments;

	public override string ToString()
	{
		return $"{Target}{Mangler.Parameters(Arguments)}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
