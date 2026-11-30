using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class ImportNode(IdentifierNode source, IEnumerable<IdentifierNode> members, Range<Position> range) : Node(range)
{
	public IdentifierNode Source { get; } = source;
	public IEnumerable<IdentifierNode> Members { get; } = members;

	public override string ToString()
	{
		return $"{Keywords.From} \"{Source}\" {Keywords.Use} {Brackets.OpenBrace} {Mangler.List(Members)} {Brackets.CloseBrace}";
	}

	public override T Accept<T>(IEvaluator<T> evaluator, Scope location)
	{
		return evaluator.Evaluate(location, this);
	}
}
