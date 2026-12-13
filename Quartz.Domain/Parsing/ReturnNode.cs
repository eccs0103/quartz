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

	public override T Accept<T>(IEvaluator<T> evaluator, Scope location)
	{
		return evaluator.Evaluate(location, this);
	}
}
