using System.Linq.Expressions;
using Quartz.Domain.Evaluating;

namespace Quartz.Application.Compiling;

internal class SpreadBinder(Site site, Module scope) : OperationBinder(site, scope)
{
	protected override Expression Miss(ParameterExpression receiver, Value value, Tag[] tags)
	{
		return receiver;
	}
}
