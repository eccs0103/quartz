using System.Linq.Expressions;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class NativeOperation(Parameter[] parameters, Tag result, LambdaExpression body) : Operation(parameters, result)
{
	public LambdaExpression Body { get; } = body;
	private Lazy<OperationContent> Content { get; } = new(() =>
	{
		ParameterExpression arguments = Expression.Parameter(typeof(Value[]));
		ParameterExpression scope = Expression.Parameter(typeof(Module));
		ParameterExpression range = Expression.Parameter(typeof(Range<Position>));
		List<Expression> values = [];
		foreach (ParameterExpression parameter in body.Parameters.Take(parameters.Length))
		{
			Expression value = Expression.ArrayIndex(arguments, Expression.Constant(values.Count));
			if (parameter.Type != typeof(Value)) value = Expression.Call(value, nameof(Value.Unbox), [parameter.Type]);
			values.Add(value);
		}
		if (body.Parameters.Count > parameters.Length) values.Add(range);
		Expression content = Expression.Convert(Expression.Invoke(body, values), typeof(object));
		return Expression.Lambda<OperationContent>(Expression.Call(new Func<Tag, object, Value>(Value.From).Method, Expression.Constant(result), content), arguments, scope, range).Compile();
	});

	public override Value Invoke(Value[] arguments, Module scope, Range<Position> range)
	{
		// A built-in asked for one oversized block (a huge repeat, pad or filled array); nothing else was allocated, so running on is safe.
		try
		{
			return Content.Value.Invoke(arguments, scope, range);
		}
		catch (OutOfMemoryException)
		{
			throw new MemoryIssue(range);
		}
	}
}
