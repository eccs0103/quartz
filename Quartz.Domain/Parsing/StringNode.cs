using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class StringNode(Node[] parts, Range<Position> range) : Node(range)
{
	public Node[] Parts { get; } = parts;

	private static string Render(Node part)
	{
		if (part is ValueNode { Value: string }) return $"{part}";
		return $"{Brackets.OpenBrace}{part}{Brackets.CloseBrace}";
	}

	public override string ToString()
	{
		return $"{Brackets.Quote}{string.Concat(Parts.Select(Render))}{Brackets.Quote}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
