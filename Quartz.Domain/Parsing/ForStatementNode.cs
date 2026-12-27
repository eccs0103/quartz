using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class ForStatementNode(IdentifierNode identifier, TagNode tag, Node collection, Node body, Range<Position> range) : Node(range)
{
	public IdentifierNode Identifier { get; } = identifier;
	public TagNode Tag { get; } = tag;
	public Node Collection { get; } = collection;
	public Node Body { get; } = body;

	public override string ToString()
	{
		return $"{Keywords.For} {Brackets.OpenParenthesis}{Identifier} {Tag} {Keywords.In} {Collection}{Brackets.CloseParenthesis} {Body}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
