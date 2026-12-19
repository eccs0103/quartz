using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class IdentifierNode(string name, Range<Position> range) : Node(range)
{
	public string Name { get; } = name;

	public override string ToString()
	{
		return Name;
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
