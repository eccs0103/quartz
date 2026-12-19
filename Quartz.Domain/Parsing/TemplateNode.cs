using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class TemplateNode(IdentifierNode target, IdentifierNode[] generics, Range<Position> range) : IdentifierNode(new Tag(target.Name, [.. generics.Select(generic => Tag.Parse(generic.Name))]).Name, range)
{
	public IdentifierNode Target { get; } = target;
	public IdentifierNode[] Generics { get; } = generics;

	public override string ToString()
	{
		return Name;
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
