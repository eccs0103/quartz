using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class NoMatchingOverloadIssue(string target, string[] arguments, Range<Position> range) : SemanticIssue($"No overload for '{target}' matches arguments {Notation.Parameters(arguments)}", range)
{
	public string Target { get; } = target;
	public string[] Arguments { get; } = arguments;
}
