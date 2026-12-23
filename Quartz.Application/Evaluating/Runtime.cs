using System.Diagnostics.CodeAnalysis;
using Quartz.Application.Compiling;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal delegate void ModuleConfigurator(ModuleBuilder module);

public class Runtime
{
	private Module Global { get; } = new(Modules.Global, null);
	private Dictionary<string, Lazy<Module>> Registry { get; } = [];

	public Runtime()
	{
		DeclareModule(Global, GlobalModule.Declare);
		DeclareModule(new(Modules.System, Global), SystemModule.Declare);
	}

	private void DeclareModule(Module module, ModuleConfigurator configurator)
	{
		Registry.Add(module.Name, new Lazy<Module>(module));
		configurator.Invoke(new ModuleBuilder(module));
	}

	internal bool TryReadModule(string name, [NotNullWhen(true)] out Module? module)
	{
		module = null;
		if (name == Modules.Global || !Registry.TryGetValue(name, out Lazy<Module>? entry)) return false;
		module = entry.Value;
		return true;
	}

	internal IEnumerable<Module> ReadModules()
	{
		return Registry.Values.Select(entry => entry.Value);
	}

	public void Evaluate(ModuleNode node)
	{
		Module workspace = new(Modules.Workspace, Global);
		Frame frame = new(workspace.GetSubscope(workspace.Name), null);
		node.Accept(new Compiler(this, workspace), frame);
		if (!workspace.TryReadClass(new Tag(Types.Developer), out Class? developer, false) || !developer.TryReadStatic("main", [], frame.Scope, out Operation? main)) throw new SymbolNotFoundIssue("main", Types.Function, ~Position.Zero);
		main.Invoke([], frame.Scope, ~Position.Zero);
	}
}
