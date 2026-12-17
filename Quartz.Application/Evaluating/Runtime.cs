using System.Diagnostics.CodeAnalysis;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal delegate void ModuleConfigurator(ModuleBuilder module);

public class Runtime
{
	private Scope Location { get; } = new(Modules.Global);
	private Dictionary<string, Module> Registry { get; } = [];
	private Compiler Compiler { get; }

	public Runtime()
	{
		Compiler = new(this);
		DeclareModule(Modules.Global, GlobalModule.Declare);
		DeclareModule(Modules.System, SystemModule.Declare);
	}

	private void DeclareModule(string name, ModuleConfigurator configurator)
	{
		Scope scope = Location;
		if (name != Modules.Global) scope = Location.GetSubscope(name);
		Module module = new(name, scope);
		Registry.Add(name, module);
		configurator.Invoke(new ModuleBuilder(module));
	}

	internal bool TryReadModule(string name, [NotNullWhen(true)] out Module? module)
	{
		if (name != Modules.Global) return Registry.TryGetValue(name, out module);
		module = null;
		return false;
	}

	internal IEnumerable<Module> ReadModules()
	{
		return Registry.Values;
	}

	public void Evaluate(Node[] nodes)
	{
		Scope workspace = Location.GetSubscope(Types.Workspace);
		foreach (Node node in nodes) new Workspace(workspace).Run(frame => node.Accept(Compiler, frame));
		if (!workspace.TryReadOperator("main", out Operator? @operator) || !@operator.TryReadOperation([], out Operation? operation) || !(operation is ScriptOperation main)) throw new SymbolNotFoundIssue("main", Types.Function, ~Position.Zero);
		main.Invoke([], workspace, ~Position.Zero);
	}
}
