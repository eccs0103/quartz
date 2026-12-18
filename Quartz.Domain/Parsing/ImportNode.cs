using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class ImportNode(ValueNode source, IdentifierNode[] members, Range<Position> range) : Node(range)
{
	public ValueNode Source { get; } = source;
	public IdentifierNode[] Members { get; } = members;

	public override string ToString()
	{
		return $"{Keywords.From} {Brackets.Quote}{Source}{Brackets.Quote} {Keywords.Use} {Brackets.OpenBrace} {Mangler.List(Members)} {Brackets.CloseBrace}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
