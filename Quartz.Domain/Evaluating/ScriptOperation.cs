using System.Linq.Expressions;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class ScriptOperation(Parameter[] parameters, string result, Lazy<OperationContent> content) : Operation(parameters, result)
{
	private Lazy<OperationContent> Content { get; } = content;

	public override Value Invoke(Value[] arguments, Scope scope, Range<Position> range)
	{
		return Content.Value.Invoke(arguments, scope, range).Expect(Result, scope, range);
	}

	public override Typed Compile(Typed[] arguments, Frame frame, Range<Position> range)
	{
		Expression values = Expression.NewArrayInit(typeof(Value), arguments.Select(argument => argument.Box()));
		Expression call = Expression.Call(Expression.Constant(this), new OperationContent(Invoke).Method, values, Expression.Constant(frame.Scope), Expression.Constant(range));
		return frame.Wrap(call, Result);
	}
}
