using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class DataNode(TagNode tag, IdentifierNode identifier, Node? value, Range<Position> range) : Node(range)
{
	public TagNode Tag { get; } = tag;
	public IdentifierNode Identifier { get; } = identifier;
	public Node? Value { get; } = value;

	public override string ToString()
	{
		if (Value == null) return $"{Identifier} {Tag}";
		return $"{Identifier} {Tag}{Operators.Colon} {Value}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
