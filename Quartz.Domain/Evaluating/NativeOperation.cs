using System.Linq.Expressions;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class NativeOperation(Parameter[] parameters, Tag result, LambdaExpression body) : Operation(parameters, result)
{
	public LambdaExpression Body { get; } = body;
	private Lazy<Delegate> Content { get; } = new(body.Compile);

	public override Value Invoke(Value[] arguments, IScope scope, Range<Position> range)
	{
		object?[] values = [.. Body.Parameters.Zip(arguments, (parameter, argument) => parameter.Type == typeof(Value) ? argument : argument.Unbox<object>())];
		if (Body.Parameters.Count > arguments.Length) values = [.. values, range];
		object? content = Content.Value.DynamicInvoke(values);
		if (content == null) throw new InvalidOperationException($"Built-in operation returned nothing for {Result}.");
		return Value.From(Result, content);
	}
}
