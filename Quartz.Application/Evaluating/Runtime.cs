using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Quartz.Application.Compiling;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Domain.Parsing;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

public class Runtime : IRegistry<string, Lazy<Module>>, IEnumerable<Lazy<Module>>
{
	private Layer<string, Lazy<Module>> Items { get; } = new(null);
	private Module Global => Items.First().Value;
	internal string[] Arguments { get; private set; } = [];

	public Runtime()
	{
		TryRegister(Modules.Global, new Lazy<Module>(() => new NativeModule(Modules.Global, null, GlobalModule.Declare, this)));
		TryRegister(Modules.Environment, new Lazy<Module>(() => new NativeModule(Modules.Environment, Global, EnvironmentModule.Declare, this)));
		TryRegister(Modules.Generators, new Lazy<Module>(() => new ScriptModule(Modules.Generators, Global, this)));
		TryRegister(Modules.Containers, new Lazy<Module>(() => new ScriptModule(Modules.Containers, Global, this)));
	}

	public IEnumerator<Lazy<Module>> GetEnumerator()
	{
		return Items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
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

	public void Evaluate(ModuleNode node, string[] arguments)
	{
		Arguments = arguments;
		Module workspace = new ScriptModule(Modules.Workspace, Global, node, this);
		if (!workspace.TryRead(new Tag(Types.Developer), out Class? developer) || !developer.TryRead(new Tag("main", [Tag.Type]), out Operation? main)) throw new SymbolNotFoundIssue("main", Types.Function, ~Position.Zero);
		main.Invoke([Value.Type(developer)], workspace, ~Position.Zero);
	}
}
