using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public class DelegateOperation(Parameter[] parameters, Tag result, OperationContent content) : Operation(parameters, result)
{
	public override Value Invoke(Value[] arguments, IScope scope, Range<Position> range)
	{
		// A built-in asked for one oversized block (a huge repeat, pad or filled array); nothing else was allocated, so running on is safe.
		try
		{
			Value result = content.Invoke(arguments, scope, range);
			if (!Result.Accepts(result.Tag, scope)) throw new TypeMismatchIssue(Result.Describe(scope), result.Tag.Describe(scope), range);
			return result;
		}
		catch (OutOfMemoryException)
		{
			throw new MemoryIssue(range);
		}
	}
}
