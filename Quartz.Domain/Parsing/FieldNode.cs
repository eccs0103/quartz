using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class FieldNode(Node target, IdentifierNode member, Range<Position> range) : Node(range)
{
	public Node Target { get; } = target;
	public IdentifierNode Member { get; } = member;

	public override string ToString()
	{
		return $"{Target}{Operators.Dot}{Member}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
