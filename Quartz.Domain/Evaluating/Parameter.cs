namespace Quartz.Domain.Evaluating;

public record Parameter(string Name, Tag Tag)
{
	public bool Accepts(Tag tag, Module scope)
	{
		return Tag.Accepts(tag, scope);
	}

	public override string ToString()
	{
		return $"{Name} {Tag}";
	}
}
