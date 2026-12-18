using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class DataNode(IdentifierNode type, IdentifierNode identifier, Node? value, Range<Position> range) : Node(range)
{
	public IdentifierNode Type { get; } = type;
	public IdentifierNode Identifier { get; } = identifier;
	public Node? Value { get; } = value;

	public override string ToString()
	{
		if (Value == null) return $"{Identifier} {Type}";
		return $"{Identifier} {Type}{Operators.Colon} {Value}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
