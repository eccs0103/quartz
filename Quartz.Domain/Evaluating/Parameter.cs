namespace Quartz.Domain.Evaluating;

public record Parameter(string Name, Tag Type)
{
	public bool Accepts(Tag tag, IScope scope)
	{
		return Type.Accepts(tag, scope);
	}

	public override string ToString()
	{
		return $"{Name} {Type}";
	}
}
