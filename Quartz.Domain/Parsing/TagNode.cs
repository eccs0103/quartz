using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class TagNode(IdentifierNode target, Range<Position> range) : IdentifierNode(target.Name, range)
{
	public IdentifierNode Target { get; } = target;

	public override string ToString()
	{
		return Name;
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
