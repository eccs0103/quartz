using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public abstract class LogicalOperatorNode(IdentifierNode @operator, Node left, Node right, Range<Position> range) : BinaryOperatorNode(@operator, left, right, range)
{
	public abstract string Symbol { get; }
	protected abstract bool Decider { get; }

	public bool IsDecidedBy(Value left)
	{
		return left.Tag == Types.Boolean && left.As<bool>().Content == Decider;
	}

	public override T Accept<T>(IEvaluator<T> evaluator, Scope location)
	{
		return evaluator.Evaluate(location, this);
	}
}
