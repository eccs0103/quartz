using System.Runtime.CompilerServices;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Semantic;

public class CallDepthIssue(Range<Position> range) : SemanticIssue("Call stack is too deep", range)
{
	public static void Ensure(Range<Position> range)
	{
		if (!RuntimeHelpers.TryEnsureSufficientExecutionStack()) throw new CallDepthIssue(range);
	}
}
