using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class InaccessibleSymbolIssue(string name, Range<Position> range) : SemanticIssue($"Symbol '{name}' is not accessible", range)
{
	public string Name { get; } = name;
}
