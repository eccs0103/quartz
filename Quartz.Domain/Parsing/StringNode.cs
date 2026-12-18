using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class StringNode(Node[] parts, Range<Position> range) : Node(range)
{
	public Node[] Parts { get; } = parts;

	private static string Render(Node part)
	{
		if (part is ValueNode { Value: string text }) return text;
		return $"{Brackets.OpenBrace}{part}{Brackets.CloseBrace}";
	}

	public override string ToString()
	{
		return $"{Brackets.Quote}{string.Concat(Parts.Select(Render))}{Brackets.Quote}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
