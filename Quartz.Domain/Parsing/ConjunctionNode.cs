using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class ConjunctionNode(IdentifierNode @operator, Node left, Node right, Range<Position> range) : LogicalOperatorNode(@operator, left, right, range)
{
	public override string Symbol => Operators.And;
	protected override bool Decider => false;
}
