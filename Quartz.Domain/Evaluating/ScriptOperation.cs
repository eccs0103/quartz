using Quartz.Domain.Exceptions;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class ScriptOperation(Parameter[] parameters, Tag result, Func<OperationContent> content, string module, string title, Range<Position> place) : Operation(parameters, result)
{
	private Lazy<OperationContent> Content { get; } = new(content);
	private string Module { get; } = module;
	private string Title { get; } = title;

	public override Value Invoke(Value[] arguments, Module scope, Range<Position> range)
	{
		try
		{
			return Content.Value.Invoke(arguments, scope, range).Expect(Result, scope, place);
		}
		// A filter, not catch and rethrow: a rethrow at every call overflows the stack in deep recursion.
		catch (Issue issue) when (issue.Leave(Module, Title, range))
		{
			throw;
		}
	}
}
