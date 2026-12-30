using Quartz.Domain;
using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;
using static Quartz.Domain.Definitions;

namespace Quartz.Application.Compiling;

internal record SpreadSite(Range<Position> Range) : Site(Notation.Operator(Operators.Spread), Range)
{
	public override Typed Resolve(Typed[] values, Emitter emitter)
	{
		IRegistry<Tag, Operation> registry = values[0].Type.Prototype;
		if (values[0].TryReadClass(out Class? owner)) registry = owner;
		if (!registry.TryRead(new Tag(Name, [values[0].Type.Tag]), out Operation? operation)) return values[0];
		return emitter.Call(operation, values, Range);
	}
}
