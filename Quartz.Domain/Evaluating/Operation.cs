using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate Value OperationContent(Value[] arguments, Module scope, Range<Position> range);

public abstract class Operation(Parameter[] parameters, Tag result)
{
	public Parameter[] Parameters { get; } = parameters;
	public string Name => Notation.Parameters(Parameters.Select(parameter => parameter.Type));
	public Tag Result { get; } = result;

	public abstract Value Invoke(Value[] arguments, Module scope, Range<Position> range);
}
