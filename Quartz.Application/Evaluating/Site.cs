using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Evaluating;

internal record Site(string Name, Range<Position> Range, Range<Position> Miss)
{
	public Site(string name, Range<Position> range) : this(name, range, range)
	{
	}

	public NoMatchingOverloadIssue Refuse(Tag[] tags)
	{
		return new NoMatchingOverloadIssue(Name, [.. tags.Select(tag => tag.Name)], Miss);
	}
}
