using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class ScriptOperation(Parameter[] parameters, string result, Lazy<OperationContent> content) : Operation(parameters, result)
{
	private Lazy<OperationContent> Content { get; } = content;

	public override Value Invoke(Value[] arguments, Scope scope, Range<Position> range)
	{
		return Content.Value.Invoke(arguments, scope, range).Expect(Result, scope, range);
	}
}
