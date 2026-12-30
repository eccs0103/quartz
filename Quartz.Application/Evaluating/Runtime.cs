using System.Diagnostics.CodeAnalysis;
using Quartz.Application.Compiling;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

public class Runtime : Container<string, Lazy<Module>>, IRegistry<string, Lazy<Module>>
{
	private Module Global => Items.First().Value;

	public Runtime(string[] arguments) : base(nameof(Runtime))
	{
		TryRegister(Modules.Global, new Lazy<Module>(() => new NativeModule(Modules.Global, null, GlobalModule.Declare, arguments)));
		TryRegister(Modules.Environment, new Lazy<Module>(() => new NativeModule(Modules.Environment, Global, EnvironmentModule.Declare, arguments)));
		TryRegister(Modules.Generators, new Lazy<Module>(() => new ScriptModule(Modules.Generators, Global, this)));
		TryRegister(Modules.Containers, new Lazy<Module>(() => new ScriptModule(Modules.Containers, Global, this)));
	}

	public bool TryRegister(string name, Lazy<Module> module)
	{
		return Items.TryRegister(name, module);
	}

	public bool TryRead(string name, [NotNullWhen(true)] out Lazy<Module>? module)
	{
		module = null;
		return name != Modules.Global && Items.TryRead(name, out module);
	}

	public void Evaluate(ModuleNode node)
	{
		Module workspace = new ScriptModule(Modules.Workspace, Global, node, this);
		if (!workspace.TryRead(new Tag(Types.Developer), out Class? developer) || !developer.TryRead(new Tag("main", [Tag.Type]), out Operation? main)) throw new SymbolNotFoundIssue("main", Types.Function, ~Position.Zero);
		main.Invoke([Value.Type(developer)], workspace, ~Position.Zero);
	}
}
