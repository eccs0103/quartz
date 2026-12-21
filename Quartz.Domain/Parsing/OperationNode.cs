using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class OperationNode(IdentifierNode identifier, ParameterNode[] parameters, IdentifierNode result, Node body, Range<Position> range) : Node(range)
{
	public IdentifierNode Identifier { get; } = identifier;
	public ParameterNode[] Parameters { get; } = parameters;
	public IdentifierNode Result { get; } = result;
	public Node Body { get; } = body;

	public override string ToString()
	{
		return $"{Identifier}{Notation.Parameters(Parameters)} {Result} {Body}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
