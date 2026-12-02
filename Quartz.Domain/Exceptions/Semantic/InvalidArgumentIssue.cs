using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class InvalidArgumentIssue(string name, string requirement, Range<Position> range) : SemanticIssue($"Argument '{name}' {requirement}", range)
{
	public string Name { get; } = name;
	public string Requirement { get; } = requirement;
}
