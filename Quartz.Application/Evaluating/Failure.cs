using System.Linq.Expressions;
using Quartz.Domain.Evaluating;
using Quartz.Domain.Exceptions;

namespace Quartz.Application.Evaluating;

internal record Failure(Issue Issue, Typed Before) : Typed(Expression.Block(Before.Content, Expression.Throw(Expression.Constant(Issue), typeof(Value))), Before.Frame.Any, Before.Frame)
{
	public override Class ReadClass()
	{
		throw Issue;
	}
}
