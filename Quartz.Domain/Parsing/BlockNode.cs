using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class BlockNode(Node[] statements, Range<Position> range) : Node(range)
{
	public Node[] Statements { get; } = statements;

	public override string ToString()
	{
		return Mangler.Block(Statements, "  ");
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
