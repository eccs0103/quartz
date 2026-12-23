namespace Quartz.Domain.Evaluating;

public abstract class Container(string name, Container? parent)
{
	public string Name { get; } = name;
	public virtual string Source { get; } = parent?.Source ?? name;
	protected Scope Location { get; } = new(name, parent?.Location);

	internal bool IsDeclared(string name)
	{
		return Location.TryReadVariable(name, out Variable? _, false);
	}

	public Scope GetSubscope(string name)
	{
		return Location.GetSubscope(name);
	}

	public IEnumerable<Variable> ScanVariables()
	{
		return Location.ScanVariables(false);
	}
}
