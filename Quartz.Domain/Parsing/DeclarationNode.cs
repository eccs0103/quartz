using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class DeclarationNode(IdentifierNode type, IdentifierNode identifier, Node? value, Range<Position> range) : Node(range)
{
	public IdentifierNode Type { get; } = type;
	public IdentifierNode Identifier { get; } = identifier;
	public Node? Value { get; } = value;

	public override string ToString()
	{
		if (Value == null) return $"{Identifier} {Type}";
		return $"{Identifier} {Type}: {Value}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
