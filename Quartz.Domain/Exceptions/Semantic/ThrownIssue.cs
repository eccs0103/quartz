using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class ThrownIssue(string type, string message, Range<Position> range) : SemanticIssue(message, range)
{
	public override string Type => type;

	public static void Raise(string type, string message, Range<Position> range)
	{
		throw new ThrownIssue(type, message, range);
	}
}
