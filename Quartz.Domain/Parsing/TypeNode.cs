using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class TypeNode(IdentifierNode identifier, ParameterNode[] parameters, InvocationNode? @base, Node[] statics, Node[] instances, Range<Position> range) : Node(range)
{
	public IdentifierNode Identifier { get; } = identifier;
	public ParameterNode[] Parameters { get; } = parameters;
	public InvocationNode? Base { get; } = @base;
	public Node[] Statics { get; } = statics;
	public Node[] Instances { get; } = instances;

	public override string ToString()
	{
		IEnumerable<string> members = Instances.Select(member => $"{member}").Concat(Statics.Select(member => $"{Keywords.Static} {member}"));
		if (Base == null) return $"{Identifier}{Notation.Parameters(Parameters)} {Notation.Block(members, "  ")}";
		return $"{Identifier}{Notation.Parameters(Parameters)} {Keywords.From} {Base} {Notation.Block(members, "  ")}";
	}

	public override TReturn Accept<TContext, TReturn>(IVisitor<TContext, TReturn> visitor, TContext context)
	{
		return visitor.Visit(context, this);
	}
}
