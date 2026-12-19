using Quartz.Shared.Helpers;

namespace Quartz.Domain.Parsing;

public class ModuleNode(ImportNode[] imports, TypeNode[] types, Range<Position> range) : Node(range)
{
	public ImportNode[] Imports { get; } = imports;
	public TypeNode[] Types { get; } = types;

	public override string ToString()
	{
		return string.Join<Node>(Environment.NewLine, [.. Imports, .. Types]);
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
