using Quartz.Domain.Exceptions;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class ScriptOperation(Parameter[] parameters, Tag result, Lazy<OperationContent> content, Origin origin) : Operation(parameters, result)
{
	private Lazy<OperationContent> Content { get; } = content;
	private Origin Origin { get; } = origin;

	public override Value Invoke(Value[] arguments, Module scope, Range<Position> range)
	{
		try
		{
			return Content.Value.Invoke(arguments, scope, range).Expect(Result, scope, range);
		}
		// A filter, not catch and rethrow: a rethrow at every call overflows the stack in deep recursion.
		catch (Issue issue) when (issue.Leave(Origin, range))
		{
			throw;
		}
	}
}
