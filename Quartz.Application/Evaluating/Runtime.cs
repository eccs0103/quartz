using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

public class Runtime
{
	private static RuntimeBuilder Builder { get; } = new();
	private Evaluator Evaluator { get; } = new();

	static Runtime()
	{
		Builder.DeclareModule(Modules.Global, GlobalModule.Declare);
		Builder.DeclareModule(Modules.System, SystemModule.Declare);
	}

	public void Evaluate(IEnumerable<Node> nodes)
	{
		Scope workspace = RuntimeBuilder.CreateWorkspace();
		foreach (Node node in nodes) node.Accept(Evaluator, workspace);
		if (!workspace.TryReadOperator("main", out Operator? @operator) || !@operator.TryReadOperation([], out Operation? main)) throw new SymbolNotFoundIssue("main", Types.Function, ~Position.Zero);
		main.Invoke([], workspace, ~Position.Zero);
	}
}
