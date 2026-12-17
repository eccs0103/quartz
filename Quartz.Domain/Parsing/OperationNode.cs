using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Domain.Parsing;

public class OperationNode(bool isStatic, IdentifierNode identifier, ParameterNode[] parameters, IdentifierNode result, Node body, Range<Position> range) : Node(range)
{
	public bool IsStatic { get; } = isStatic;
	public IdentifierNode Identifier { get; } = identifier;
	public ParameterNode[] Parameters { get; } = parameters;
	public IdentifierNode Result { get; } = result;
	public Node Body { get; } = body;

	public override string ToString()
	{
		if (IsStatic) return $"{Keywords.Static} {Identifier}{Mangler.Parameters(Parameters)} {Result} {Body}";
		return $"{Identifier}{Mangler.Parameters(Parameters)} {Result} {Body}";
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
