using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Compiling;

internal record Site(string Name, Range<Position> Range, Range<Position> Miss)
{
	public Site(string name, Range<Position> range) : this(name, range, range)
	{
	}

	public virtual Typed Resolve(Typed[] values, Emitter emitter)
	{
		Tag[] tags = [.. values.Select(value => value.Type.Tag)];
		string name = values[0].Type.Name;
		if (values[0].TryReadClass(out Class? owner))
		{
			name = owner.Name;
			if (owner.TryRead(new Tag(Name, [.. tags.Skip(1)]), out Operation? owned)) return emitter.Call(owned, [.. values.Skip(1)], Range);
		}
		if (values[0].Type.Prototype.TryRead(new Tag(Name, tags), out Operation? operation)) return emitter.Call(operation, values, Range);
		return emitter.Block(values).Fail(new NoMatchingOverloadIssue($"{name}.{Name}", [.. tags.Skip(1).Select(tag => tag.Describe(emitter.Scope))], Miss));
	}
}
