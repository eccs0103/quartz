using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions.Semantic;

namespace Quartz.Application.Compiling;

internal class OperatorBinder(Site site, Module scope) : OperationBinder(site, scope)
{
	protected override Expression Miss(ParameterExpression receiver, Value value, Tag[] tags)
	{
		return Expression.Throw(Expression.Constant(new NoMatchingOverloadIssue(Site.Name, [.. tags.Skip(1).Select(tag => tag.Describe(Scope))], Site.Miss)), typeof(Value));
	}
}
