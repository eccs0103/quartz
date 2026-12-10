using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class NoMatchingOverloadIssue(string target, string[] parameters, Range<Position> range) : SemanticIssue($"No overload for '{target}' matches arguments {Mangler.Parameters(parameters)}", range)
{
	public string Target { get; } = target;
	public string[] Parameters { get; } = parameters;
}
