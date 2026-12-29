using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public abstract class Node(Range<Position> range)
{
	public Range<Position> Range { get; } = range;
	protected virtual int Strength => 7;

	protected string Format(Node child, int strength)
	{
		if (child.Strength < strength) return $"{Brackets.OpenParenthesis}{child}{Brackets.CloseParenthesis}";
		return $"{child}";
	}

	public abstract TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context);
}
