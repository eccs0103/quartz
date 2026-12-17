using System.Text;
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
		const string indent = "  ";
		StringBuilder builder = new();
		builder.Append($"{Identifier}{Mangler.Parameters(Parameters)}");
		if (Base != null) builder.Append($" {Keywords.From} {Base}");
		builder.AppendLine($" {Brackets.OpenBrace}");
		foreach (Node member in Data.Concat<Node>(Operations))
		{
			string @string = $"{member}";
			builder.Append(indent);
			builder.AppendLine(@string.Replace(Environment.NewLine, $"{Environment.NewLine}{indent}"));
		}
		builder.Append(Brackets.CloseBrace);
		return builder.ToString();
	}

	public override TReturn Accept<TContext, TReturn>(IEvaluator<TContext, TReturn> evaluator, TContext context)
	{
		return evaluator.Evaluate(context, this);
	}
}
