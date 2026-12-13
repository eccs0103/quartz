using Quartz.Domain.Evaluating;
using Quartz.Shared.Helpers;

namespace Quartz.Domain.Exceptions.Flow;

public class ReturnSignal(Value value, Range<Position> range) : Issue("Unhandled return", range)
{
	public Value Value { get; } = value;
}
