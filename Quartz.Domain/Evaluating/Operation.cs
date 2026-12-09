using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate Value OperationContent(Value[] arguments, Scope scope, Range<Position> range);

public class Operation(IEnumerable<Parameter> parameters, string result, OperationContent content)
{
	public Parameter[] Parameters { get; } = [.. parameters];
	public string Name => Mangler.Parameters(Parameters.Select(parameter => parameter.Type));
	public string Result { get; } = result;

	public Value Invoke(Value[] arguments, Scope scope, Range<Position> range)
	{
		for (int index = 0; index < Parameters.Length; index++)
		{
			if (index == arguments.Length) throw new ArgumentCountIssue(Name, Parameters.Length, index, range);
			Parameter expected = Parameters[index];
			Value provided = arguments[index];
			if (!expected.Accepts(provided.Tag, scope)) throw new TypeMismatchIssue(expected.Type, provided.Tag, range);
		}
		Value[] results = arguments;
		if (arguments.Length > Parameters.Length) results = [.. arguments.Take(Parameters.Length)];
		// A built-in asked for one oversized block (a huge repeat, pad or resize); nothing else was allocated, so running on is safe.
		try
		{
			Value result = content.Invoke(results, scope, range);
			if (!TypeHelper.IsCompatible(Result, result.Tag, scope)) throw new TypeMismatchIssue(Result, result.Tag, range);
			return result;
		}
		catch (OutOfMemoryException)
		{
			throw new MemoryIssue(range);
		}
	}
}
