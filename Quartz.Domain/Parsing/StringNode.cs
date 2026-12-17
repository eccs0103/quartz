using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class StringNode(Node[] parts, Range<Position> range) : Node(range)
{
	public Node[] Parts { get; } = parts;

	private static string Render(Node part)
	{
		if (part is ValueNode { Value: string text }) return text;
		return $"{{{part}}}";
	}

	public override string ToString()
	{
		return $"\"{string.Concat(Parts.Select(Render))}\"";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
