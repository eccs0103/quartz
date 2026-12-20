using Quartz.Domain.Exceptions;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class ScriptOperation(Parameter[] parameters, Tag result, Lazy<OperationContent> content, string identity) : Operation(parameters, result)
{
	private Lazy<OperationContent> Content { get; } = content;
	private string Identity { get; } = identity;

	public override Value Invoke(Value[] arguments, Scope scope, Range<Position> range)
	{
		try
		{
			return Content.Value.Invoke(arguments, scope, range).Expect(Result, scope, range);
		}
		// A filter, not catch and rethrow: a rethrow at every call overflows the stack in deep recursion.
		catch (Issue issue) when (issue.Leave(Identity, range))
		{
			throw;
		}
	}
}
