using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

public partial class Runtime
{
	private RuntimeBuilder Builder { get; } = new();
	private Evaluator Evaluator { get; } = new();

	public Runtime()
	{
		Builder.DeclareModule(Modules.Global, DeclareGlobal);
		Builder.DeclareModule(Modules.System, DeclareSystem);
	}

	public void Evaluate(IEnumerable<Node> nodes)
	{
		foreach (Node node in nodes) node.Accept(Evaluator, RuntimeBuilder.Workspace);
		if (!RuntimeBuilder.Workspace.TryRead("main", out Operator? @operator) || !@operator.TryReadOperation([], out Operation? main)) throw new SymbolNotFoundIssue("main", Types.Function, ~Position.Zero);
		main.Invoke([], RuntimeBuilder.Workspace, ~Position.Zero);
	}

	private static Value CreateBoolean(bool condition)
	{
		if (condition) return Value.True;
		return Value.False;
	}
}
