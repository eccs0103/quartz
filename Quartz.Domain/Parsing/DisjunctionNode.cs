using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class DisjunctionNode(IdentifierNode @operator, Node left, Node right, Range<Position> range) : LogicalOperatorNode(@operator, left, right, range)
{
	public override string Symbol => Operators.Or;
	protected override bool Decider => true;
}
