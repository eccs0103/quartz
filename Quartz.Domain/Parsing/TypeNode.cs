using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class TypeNode(IdentifierNode identifier, ParameterNode[] parameters, InvocationNode? @base, DataNode[] data, OperationNode[] operations, Range<Position> range) : Node(range)
{
	public IdentifierNode Identifier { get; } = identifier;
	public ParameterNode[] Parameters { get; } = parameters;
	public InvocationNode? Base { get; } = @base;
	public DataNode[] Data { get; } = data;
	public OperationNode[] Operations { get; } = operations;

	public override string ToString()
	{
		if (Base == null) return $"{Identifier}{Mangler.Parameters(Parameters)} {Mangler.Block(Data.Concat<Node>(Operations), "  ")}";
		return $"{Identifier}{Mangler.Parameters(Parameters)} {Keywords.From} {Base} {Mangler.Block(Data.Concat<Node>(Operations), "  ")}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
