using System.Linq.Expressions;
using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class NativeOperation(Parameter[] parameters, string result, LambdaExpression body) : Operation(parameters, result)
{
	private LambdaExpression Body { get; } = body;
	private Lazy<Delegate> Content { get; } = new(body.Compile);

	public override Typed Compile(Typed[] arguments, Frame frame, Range<Position> range)
	{
		IEnumerable<Expression> values = Body.Parameters.Zip(arguments, (parameter, argument) => argument.Represent(parameter.Type));
		if (Body.Parameters.Count > arguments.Length) values = values.Append(Expression.Constant(range));
		Expression call = Expression.Invoke(Body, values);
		if (call.Type.IsValueType) return frame.Wrap(call, Result);
		// A built-in asked for one oversized block (a huge repeat, pad or filled array); nothing else was allocated, so running on is safe.
		Expression memory = Expression.Throw(Expression.Constant(new MemoryIssue(range)), call.Type);
		return frame.Wrap(Expression.TryCatch(call, Expression.Catch(typeof(OutOfMemoryException), memory)), Result);
	}

	public override Value Invoke(Value[] arguments, Scope scope, Range<Position> range)
	{
		object?[] values = [.. Body.Parameters.Zip(arguments, (parameter, argument) => parameter.Type == typeof(Value) ? argument : argument.Content)];
		if (Body.Parameters.Count > arguments.Length) values = [.. values, range];
		object? content = Content.Value.DynamicInvoke(values);
		if (content == null) throw new InvalidOperationException($"Built-in operation returned nothing for {Result}.");
		return Value.From(Result, content);
	}
}
