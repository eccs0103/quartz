using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Application.Compiling;

internal class ReadOnlyLocal(Expression slot, Class type, string name) : Local(slot, type)
{
	public override Typed Write(Typed value, Range<Position> range)
	{
		return value.Fail(new ImmutableAssignmentIssue(name, range));
	}
}
