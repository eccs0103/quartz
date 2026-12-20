using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class ThrownIssue(string message, Range<Position> range) : SemanticIssue(message, range)
{
	public static void Raise(string message, Range<Position> range)
	{
		throw new ThrownIssue(message, range);
	}
}
