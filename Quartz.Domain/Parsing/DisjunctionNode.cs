using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class DisjunctionNode(IdentifierNode @operator, Node left, Node right, Range<Position> range) : LogicalOperatorNode(@operator, left, right, range)
{
	protected override bool Decider => true;
}
