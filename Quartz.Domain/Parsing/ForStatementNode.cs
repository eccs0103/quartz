using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class ForStatementNode(IdentifierNode identifier, IdentifierNode type, Node collection, Node body, Range<Position> range) : Node(range)
{
	public IdentifierNode Identifier { get; } = identifier;
	public IdentifierNode Type { get; } = type;
	public Node Collection { get; } = collection;
	public Node Body { get; } = body;

	public override string ToString()
	{
		return $"{Keywords.For} {Brackets.OpenParen}{Identifier} {Type} {Keywords.In} {Collection}{Brackets.CloseParen} {Body}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
