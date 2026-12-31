using Quartz.Domain.Evaluating;

namespace Quartz.Application.Evaluating;

internal delegate void ModuleConfigurator(ModuleBuilder module, string[] arguments);

internal class NativeModule : Module
{
	public NativeModule(string name, Module? parent, ModuleConfigurator configurator, string[] arguments) : base(name, parent)
	{
		parent?.TryRegister(name, this);
		configurator.Invoke(new ModuleBuilder(this), arguments);
	}
}
