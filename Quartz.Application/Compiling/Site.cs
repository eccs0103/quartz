using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Compiling;

internal record Site(string Name, Range<Position> Range, Range<Position> Miss)
{
	public Site(string name, Range<Position> range) : this(name, range, range)
	{
	}

	public NoMatchingOverloadIssue Refuse(string owner, Tag[] tags, Module scope)
	{
		return new NoMatchingOverloadIssue($"{owner}.{Name}", [.. tags.Select(tag => tag.Describe(scope))], Miss);
	}
}
