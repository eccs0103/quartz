using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class ArrayNode(Node[] elements, Range<Position> range) : Node(range)
{
	public Node[] Elements { get; } = elements;

	public override string ToString()
	{
		return Notation.Collection(Elements);
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
