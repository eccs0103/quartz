using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class FileIssue(string path, string problem, Range<Position> range) : SemanticIssue($"File '{path}' {problem}", range)
{
	public string Path { get; } = path;
	public string Problem { get; } = problem;
}
