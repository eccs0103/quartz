using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class IdentifierNode(string name, Range<Position> range) : Node(range)
{
	public string Name { get; } = name;

	public override string ToString()
	{
		return Name;
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
