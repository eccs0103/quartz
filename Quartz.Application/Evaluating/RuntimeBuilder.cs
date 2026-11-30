using Quartz.Domain.Evaluating;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Evaluating;

internal delegate void ModuleConfigurator(ModuleBuilder module);

internal class RuntimeBuilder
{
	private const string NameGlobal = "@";
	private static Scope Location { get; } = new(NameGlobal);
	private Module Global { get; } = new(NameGlobal, Location);
	private Module Library { get; } = new(Libraries.System, System);

	public static Scope Workspace { get; } = Location.GetSubscope(Types.Workspace);
	public static Scope System { get; } = Location.GetSubscope(Libraries.System);

	public void DeclareModule(ModuleConfigurator configurator)
	{
		configurator.Invoke(new ModuleBuilder(Global, Location));
	}

	public void DeclareLibrary(ModuleConfigurator configurator)
	{
		configurator.Invoke(new ModuleBuilder(Library, System));
	}
}
