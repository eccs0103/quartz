using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class DataNotInitializedIssue(string name, Range<Position> range) : SemanticIssue($"Data '{name}' must be initialized", range)
{
	public string Name { get; } = name;
}
