using System.Diagnostics.CodeAnalysis;
using Quartz.Domain.Evaluating;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal delegate void ModuleConfigurator(ModuleBuilder module);

internal class RuntimeBuilder
{
	private static Scope Location { get; } = new(Modules.Global);
	private static Dictionary<string, Module> Registry { get; } = [];

	public void DeclareModule(string name, ModuleConfigurator configurator)
	{
		Scope scope = Location;
		if (name != Modules.Global) scope = Location.GetSubscope(name);
		Module module = new(name, scope);
		Registry.Add(name, module);
		configurator.Invoke(new ModuleBuilder(module, scope));
	}

	public static Scope CreateWorkspace()
	{
		return Location.GetSubscope(Types.Workspace);
	}

	public static bool TryReadModule(string name, [NotNullWhen(true)] out Module? module)
	{
		if (name != Modules.Global) return Registry.TryGetValue(name, out module);
		module = null;
		return false;
	}

	public static IEnumerable<Module> ReadModules()
	{
		return Registry.Values;
	}
}
