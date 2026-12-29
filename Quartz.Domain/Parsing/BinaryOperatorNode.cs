using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class BinaryOperatorNode(IdentifierNode @operator, Node left, Node right, Range<Position> range) : OperatorNode(@operator, range)
{
	public Node Left { get; } = left;
	public Node Right { get; } = right;

	protected override int Strength => Strengths[Operator.Name];
	private static Dictionary<string, int> Strengths { get; } = new()
	{
		{ Operators.Multiply, 5 }, { Operators.Divide, 5 }, { Operators.Modulo, 5 },
		{ Operators.Plus, 4 }, { Operators.Minus, 4 },
		{ Operators.Greater, 3 }, { Operators.Less, 3 }, { Operators.GreaterOrEqual, 3 }, { Operators.LessOrEqual, 3 }, { Operators.Equal, 3 }, { Operators.NotEqual, 3 },
		{ Keywords.And, 2 },
		{ Keywords.Or, 1 }
	};

	public override string ToString()
	{
		return $"{Format(Left, Strength)} {Operator} {Format(Right, Strength + 1)}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
