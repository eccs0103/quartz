namespace Quartz.Domain.Evaluating;

public record Parameter(string Name, string Type)
{
	public bool Accepts(string tag, Scope scope)
	{
		return TypeHelper.IsCompatible(Type, tag, scope);
	}

	public override string ToString()
	{
		return $"{Name} {Type}";
	}
}
