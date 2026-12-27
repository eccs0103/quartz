using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class ParameterNode(TagNode tag, IdentifierNode identifier, Range<Position> range) : Node(range)
{
	public TagNode Tag { get; } = tag;
	public IdentifierNode Identifier { get; } = identifier;

	public override string ToString()
	{
		return $"{Identifier} {Tag}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
