using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Compiling;

internal record ConstructorSite(Operator Constructor, string Name, Range<Position> Range, Range<Position> Miss) : Site(Name, Range, Miss)
{
	public override Typed Resolve(Typed[] values, Emitter emitter)
	{
		Tag[] tags = [.. values.Select(value => value.Type.Tag)];
		if (Constructor.TryRead(new Tag(Constructor.Name, tags), out Operation? operation)) return emitter.Call(operation, values, Range);
		return emitter.Block(values).Fail(new NoMatchingOverloadIssue(Name, [.. tags.Select(tag => tag.Describe(emitter.Scope))], Miss));
	}
}
