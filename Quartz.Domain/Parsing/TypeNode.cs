using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class TypeNode(IdentifierNode target, Range<Position> range) : IdentifierNode(target.Name, range)
{
	public IdentifierNode Target { get; } = target;

	public override string ToString()
	{
		return Name;
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
