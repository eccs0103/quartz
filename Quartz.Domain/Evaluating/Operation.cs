using Quartz.Domain.Exceptions.Semantic;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate Value OperationContent(Value[] arguments, Scope scope, Range<Position> range);

public class Operation(string name, IEnumerable<string> parameters, string result, OperationContent content, Scope location)
{
	public string Name { get; } = name;
	public string[] Parameters { get; } = [.. parameters];
	public string Result { get; } = result;

	public Value Invoke(Value[] arguments, Scope scope, Range<Position> range)
	{
		for (int index = 0; index < Parameters.Length; index++)
		{
			if (index == arguments.Length) throw new ArgumentCountIssue(Name, Parameters.Length, index, range);
			string expected = Parameters[index];
			Value provided = arguments[index];
			if (!TypeHelper.IsCompatible(expected, provided.Tag, scope)) throw new TypeMismatchIssue(expected, provided.Tag, range);
		}
		Value[] results = arguments;
		if (arguments.Length > Parameters.Length) results = [.. arguments.Take(Parameters.Length)];
		Value result = content.Invoke(results, scope, range);
		if (!TypeHelper.IsCompatible(Result, result.Tag, scope)) throw new TypeMismatchIssue(Result, result.Tag, range);
		return result;
	}
}
