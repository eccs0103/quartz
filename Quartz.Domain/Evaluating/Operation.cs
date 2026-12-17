using Quartz.Shared.Helpers;

namespace Quartz.Domain.Evaluating;

public delegate Value OperationContent(Value[] arguments, Scope scope, Range<Position> range);

public abstract class Operation(Parameter[] parameters, string result)
{
	public Parameter[] Parameters { get; } = parameters;
	public string Name => Mangler.Parameters(Parameters.Select(parameter => parameter.Type));
	public string Result { get; } = result;

	public abstract Typed Compile(Typed[] arguments, Frame frame, Range<Position> range);

	public abstract Value Invoke(Value[] arguments, Scope scope, Range<Position> range);
}
