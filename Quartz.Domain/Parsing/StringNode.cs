using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class StringNode(IEnumerable<Node> parts, Range<Position> range) : Node(range)
{
	public IEnumerable<Node> Parts { get; } = parts;

	private static string Render(Node part)
	{
		if (part is ValueNode { Value: string text }) return text;
		return $"{{{part}}}";
	}

	public override string ToString()
	{
		return $"\"{string.Concat(Parts.Select(Render))}\"";
	}

	public override T Accept<T>(IEvaluator<T> evaluator, Scope location)
	{
		return evaluator.Evaluate(location, this);
	}
}
