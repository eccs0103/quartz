using Quartz.Domain.Evaluating;

namespace Quartz.Application.Evaluating;

internal delegate void ModuleConfigurator(ModuleBuilder module, Runtime runtime);

internal class NativeModule : Module
{
	public NativeModule(string name, Module? parent, ModuleConfigurator configurator, Runtime runtime) : base(name, parent)
	{
		configurator.Invoke(new ModuleBuilder(this), runtime);
	}
}
