namespace Quartz.Domain.Evaluating;

public class Substitution : Module
{
	public Substitution(string[] generics, Class[] arguments, Module module) : base(module.Name, module)
	{
		foreach ((string generic, Class argument) in generics.Zip(arguments)) TryRegister(new Tag(generic), argument);
	}
}
