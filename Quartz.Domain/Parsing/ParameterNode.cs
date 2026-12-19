using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class ParameterNode(IdentifierNode type, IdentifierNode identifier, Range<Position> range) : Node(range)
{
	public IdentifierNode Type { get; } = type;
	public IdentifierNode Identifier { get; } = identifier;

	public override string ToString()
	{
		return $"{Identifier} {Type}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
